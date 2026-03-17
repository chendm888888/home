using System.Globalization;
using ConsoleTables;
using JzDevOpsRequirements.Models;
using JzDevOpsRequirements.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace JzDevOpsRequirements;

internal static class Program
{
    private static IConfigurationRoot? _configuration;
    private static JzDevOpsOptions? _jzOptions;
    private static OutputOptions? _outputOptions;
    private static StorageApiOptions? _storageApiOptions;
    private static InteractiveOptions? _interactiveOptions;
    private static AuthService? _authService;
    private static RequirementsService? _requirementsService;
    private static HttpIssueRepository? _httpRepository;
    private static FetchState _fetchState = new();
    private static CancellationTokenSource? _shutdownTokenSource;

    private sealed class FetchState
    {
        public string? LastUpdateTime { get; set; }
        public string? LastSource { get; set; }
        public string? LastJsonPath { get; set; }
        public string? LastCsvPath { get; set; }
        public string? UpdatedAt { get; set; }
    }

    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        _shutdownTokenSource = new CancellationTokenSource();
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            _shutdownTokenSource.Cancel();
        };

        InitializeConfiguration(args);
        InitializeServices();

        if (!await EnsureAuthenticatedAsync())
        {
            Environment.ExitCode = 1;
            return;
        }

        if (await TryHandleCommandAsync(args))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(_fetchState.LastUpdateTime) || HasConfiguredTimeDefaults())
        {
            await RunAutoPollingAsync();
            return;
        }

        await RunInteractiveMenuAsync();
    }

    private static void InitializeConfiguration(string[] args)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, false)
            .AddJsonFile("appsettings.local.json", true, false)
            .AddJsonFile("credentials.json", true, false)
            .AddJsonFile("credentials.local.json", true, false)
            .AddEnvironmentVariables("JZDEVOPS_");

        var configPath = GetConfigPath(args);
        if (!string.IsNullOrWhiteSpace(configPath) && File.Exists(configPath))
        {
            builder.AddJsonFile(configPath, false, false);
        }

        _configuration = builder.Build();
        _jzOptions = new JzDevOpsOptions
        {
            BaseUrl = GetString("JzDevOps:BaseUrl", "http://jzdevops.szkingdom.com:8080"),
            LoginEndpoint = GetString("JzDevOps:LoginEndpoint", "/gateway/core/core/user/security/ajaxLogin"),
            LoggedUserInfoEndpoint = GetString("JzDevOps:LoggedUserInfoEndpoint", "/gateway/core/core/user/security/getLoggedUserInfo"),
            EncryptKeyEndpoint = GetString("JzDevOps:EncryptKeyEndpoint", "/gateway/core/core/system/base/getEncryptKey"),
            GlobalSearchEndpoint = GetString("JzDevOps:GlobalSearchEndpoint", "/gateway/core/core/global/search/listResult"),
            SearchIssueEndpoint = GetString("JzDevOps:SearchIssueEndpoint", "/gateway/issue/issue/issue/searchIssue"),
            IssueDetailEndpoint = GetString("JzDevOps:IssueDetailEndpoint", "/gateway/issue/issue/issue/detail"),
            UserName = GetNullableString("JzDevOps:UserName"),
            Password = GetNullableString("JzDevOps:Password"),
            Token = GetNullableString("JzDevOps:Token"),
            DefaultProjectId = GetNullableString("JzDevOps:DefaultProjectId"),
            DefaultPageSize = GetInt("JzDevOps:DefaultPageSize", 20),
            MaxPageSize = GetInt("JzDevOps:MaxPageSize", 100),
            MaxRecords = GetInt("JzDevOps:MaxRecords", 500),
            TimeoutSeconds = GetInt("JzDevOps:TimeoutSeconds", 30),
            DetailConcurrency = GetInt("JzDevOps:DetailConcurrency", 4)
        };
        _outputOptions = new OutputOptions
        {
            OutputDirectory = GetNullableString("Output:OutputDirectory"),
            DefaultFormat = GetString("Output:DefaultFormat", "json")
        };
        _storageApiOptions = new StorageApiOptions
        {
            Enabled = GetBool("StorageApi:Enabled", GetBool("MySql:Enabled", false)),
            BaseUrl = GetNullableString("StorageApi:BaseUrl"),
            TableName = GetString("StorageApi:TableName", GetString("MySql:TableName", "jzdevops_requirements")),
            TimeoutSeconds = GetInt("StorageApi:TimeoutSeconds", _jzOptions.TimeoutSeconds),
            HealthEndpoint = GetString("StorageApi:HealthEndpoint", "/health"),
            DataEndpointBase = GetString("StorageApi:DataEndpointBase", "/api/data")
        };
        _interactiveOptions = new InteractiveOptions
        {
            DefaultTimeType = GetString("Interactive:DefaultTimeType", "update"),
            DefaultStartTime = GetNullableDateTime("Interactive:DefaultStartTime"),
            DefaultEndTime = GetNullableDateTime("Interactive:DefaultEndTime"),
            DefaultMaxRecords = GetNullableInt("Interactive:DefaultMaxRecords"),
            DefaultIncludeDetails = GetBool("Interactive:DefaultIncludeDetails", true),
            PollIntervalSeconds = GetInt("Interactive:PollIntervalSeconds", 10)
        };
        _fetchState = LoadFetchState();
    }

    private static void InitializeServices()
    {
        var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(Math.Max(5, _jzOptions!.TimeoutSeconds)) };
        _authService = new AuthService(httpClient, _jzOptions.BaseUrl, _jzOptions.LoginEndpoint, _jzOptions.LoggedUserInfoEndpoint, _jzOptions.EncryptKeyEndpoint);
        _requirementsService = new RequirementsService(httpClient, _jzOptions.BaseUrl, _jzOptions.GlobalSearchEndpoint, _jzOptions.SearchIssueEndpoint, _jzOptions.IssueDetailEndpoint, _jzOptions.DefaultPageSize, _jzOptions.MaxPageSize, _jzOptions.DetailConcurrency);
        _httpRepository = new HttpIssueRepository(new HttpClient(), _storageApiOptions!);
    }

    private static async Task<bool> EnsureAuthenticatedAsync()
    {
        if (!string.IsNullOrWhiteSpace(_jzOptions!.Token))
        {
            _authService!.SetToken(_jzOptions.Token);
            return true;
        }

        if (!string.IsNullOrWhiteSpace(_jzOptions.UserName) && !string.IsNullOrWhiteSpace(_jzOptions.Password))
        {
            return await _authService!.LoginAsync(_jzOptions.UserName, _jzOptions.Password);
        }

        Console.Write("用户名: ");
        var userName = Console.ReadLine()?.Trim();
        Console.Write("密码: ");
        var password = ReadPassword();
        return !string.IsNullOrWhiteSpace(userName) &&
               !string.IsNullOrWhiteSpace(password) &&
               await _authService!.LoginAsync(userName, password);
    }

    private static async Task<bool> TryHandleCommandAsync(string[] args)
    {
        var filtered = args.Where((arg, index) => !string.Equals(arg, "--config", StringComparison.OrdinalIgnoreCase) && (index == 0 || !string.Equals(args[index - 1], "--config", StringComparison.OrdinalIgnoreCase))).ToArray();
        if (filtered.Length == 0) return false;

        switch (filtered[0].ToLowerInvariant())
        {
            case "time":
            case "sync":
                await ExecuteTimeRangeQueryAsync(filtered.Skip(1).ToArray());
                return true;
            case "id":
                await ExecuteIssueByIdAsync(filtered.Skip(1).ToArray());
                return true;
            case "ids":
                await ExecuteIssuesByIdsAsync(filtered.Skip(1).ToArray());
                return true;
            case "search":
                await ExecuteSearchAsync(filtered.Skip(1).ToArray());
                return true;
            case "projects":
                await ExecuteProjectSearchAsync(filtered.Skip(1).ToArray());
                return true;
            default:
                return false;
        }
    }

    private static async Task RunInteractiveMenuAsync()
    {
        Console.Write("输入选项(默认1=按时间): ");
        var choice = Console.ReadLine();
        switch (string.IsNullOrWhiteSpace(choice) ? "1" : choice.Trim())
        {
            case "1": await QueryByTimeRangeAsync(); break;
            case "2": await ExecuteIssueByIdAsync(Array.Empty<string>()); break;
            case "3": await ExecuteIssuesByIdsAsync(Array.Empty<string>()); break;
            case "4": await ExecuteSearchAsync(Array.Empty<string>()); break;
            case "5": await ExecuteProjectSearchAsync(Array.Empty<string>()); break;
        }
    }

    private static async Task QueryByTimeRangeAsync()
    {
        var startTime = ResolveStartTime();
        var endTime = ResolveEndTime();
        if (startTime > endTime)
        {
            endTime = startTime;
        }

        var issues = await _requirementsService!.GetAllIssuesByTimeRangeAsync(
            startTime, endTime, NormalizeTimeType(_interactiveOptions!.DefaultTimeType),
            _jzOptions!.DefaultProjectId, _interactiveOptions.DefaultMaxRecords ?? _jzOptions.MaxRecords, _interactiveOptions.DefaultIncludeDetails);
        await HandleIssuesAsync(issues, "time");
    }

    private static async Task RunAutoPollingAsync()
    {
        var intervalSeconds = Math.Max(1, _interactiveOptions?.PollIntervalSeconds ?? 10);

        while (!(_shutdownTokenSource?.IsCancellationRequested ?? false))
        {
            try
            {
                await QueryByTimeRangeAsync();
            }
            catch (OperationCanceledException) when (_shutdownTokenSource?.IsCancellationRequested ?? false)
            {
                break;
            }
            catch (Exception ex)
            {
                await WriteErrorLogAsync("auto-polling", ex);
                Console.WriteLine($"执行异常，已写入错误日志，将在 {intervalSeconds} 秒后继续下一次执行。");
            }

            if (_shutdownTokenSource?.IsCancellationRequested ?? false)
            {
                break;
            }

            Console.WriteLine($"等待 {intervalSeconds} 秒后继续获取...");

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), _shutdownTokenSource!.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private static async Task ExecuteTimeRangeQueryAsync(string[] args)
    {
        var timeType = args.Length > 0 ? NormalizeTimeType(args[0]) : NormalizeTimeType(_interactiveOptions!.DefaultTimeType);
        var start = args.Length > 1 && TryParseDateTime(args[1], out var parsedStart) ? parsedStart : ResolveStartTime();
        var end = args.Length > 2 && TryParseDateTime(args[2], out var parsedEnd) ? parsedEnd : ResolveEndTime();
        if (start > end)
        {
            end = start;
        }

        var projectId = args.Length > 3 ? args[3] : _jzOptions!.DefaultProjectId;
        var maxRecords = args.Length > 4 && int.TryParse(args[4], out var parsedMax) ? parsedMax : (_interactiveOptions!.DefaultMaxRecords ?? _jzOptions!.MaxRecords);
        var includeDetails = args.Length > 5 ? ParseBool(args[5], _interactiveOptions!.DefaultIncludeDetails) : _interactiveOptions!.DefaultIncludeDetails;
        var issues = await _requirementsService!.GetAllIssuesByTimeRangeAsync(start, end, timeType, projectId, maxRecords, includeDetails);
        await HandleIssuesAsync(issues, "time");
    }

    private static async Task ExecuteIssueByIdAsync(string[] args)
    {
        var issueId = args.Length > 0 ? args[0] : Prompt("需求ID/编号");
        if (string.IsNullOrWhiteSpace(issueId)) return;
        var issue = await _requirementsService!.GetIssueByIdAsync(issueId, _jzOptions!.DefaultProjectId);
        await HandleIssuesAsync(issue == null ? new List<IssueModel>() : new List<IssueModel> { issue }, "id");
    }

    private static async Task ExecuteIssuesByIdsAsync(string[] args)
    {
        var raw = args.Length > 0 ? args[0] : Prompt("多个需求ID/编号，逗号分隔");
        if (string.IsNullOrWhiteSpace(raw)) return;
        var issues = await _requirementsService!.GetIssuesByIdsAsync(raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), _jzOptions!.DefaultProjectId);
        await HandleIssuesAsync(issues, "ids");
    }

    private static async Task ExecuteSearchAsync(string[] args)
    {
        var keyword = args.Length > 0 ? args[0] : Prompt("关键词");
        if (string.IsNullOrWhiteSpace(keyword)) return;
        var maxRecords = args.Length > 1 && int.TryParse(args[1], out var parsedMax) ? parsedMax : (_interactiveOptions!.DefaultMaxRecords ?? 100);
        var issues = await _requirementsService!.SearchAllIssuesByKeywordAsync(keyword, _jzOptions!.DefaultProjectId, null, maxRecords, _interactiveOptions!.DefaultIncludeDetails);
        await HandleIssuesAsync(issues, "search");
    }

    private static async Task ExecuteProjectSearchAsync(string[] args)
    {
        var keyword = args.Length > 0 ? args[0] : Prompt("项目关键词");
        if (string.IsNullOrWhiteSpace(keyword)) return;
        var projects = await _requirementsService!.SearchProjectsByKeywordAsync(keyword);
        var table = new ConsoleTable("ProjectId", "Code", "Name", "SampleIssue");
        foreach (var project in projects.Take(50))
        {
            table.AddRow(project.ProjectId ?? string.Empty, project.ProjectAs ?? string.Empty, project.ProjectName ?? string.Empty, project.SampleIssueNum ?? project.SampleIssueId ?? string.Empty);
        }
        table.Write(Format.Alternative);
    }

    private static async Task HandleIssuesAsync(List<IssueModel> issues, string source)
    {
        if (issues.Count == 0)
        {
            Console.WriteLine("未查询到数据。");
            return;
        }

        var table = new ConsoleTable("ID", "编号", "项目", "标题", "状态", "更新时间");
        foreach (var issue in issues.Take(50))
        {
            table.AddRow(issue.StorageKey, issue.IssueNum ?? string.Empty, issue.DisplayProjectName, Truncate(issue.Title, 40), issue.StatusName ?? issue.Status ?? string.Empty, issue.UpdateTime ?? issue.CreateTime ?? string.Empty);
        }
        table.Write(Format.Alternative);
        Console.WriteLine($"共 {issues.Count} 条。");
        await PersistIssuesAsync(issues, source);
    }

    private static async Task PersistIssuesAsync(List<IssueModel> issues, string source)
    {
        var target = ResolvePersistTarget();
        string? jsonPath = null;
        string? csvPath = null;

        if (target.Contains("json", StringComparison.OrdinalIgnoreCase))
        {
            jsonPath = await _requirementsService!.SaveIssuesToFileAsync(issues, Path.Combine(GetOutputDirectory(), "requirements_latest.json"));
            Console.WriteLine($"已保存 JSON: {jsonPath}");
        }

        if (target.Contains("csv", StringComparison.OrdinalIgnoreCase))
        {
            csvPath = await _requirementsService!.SaveIssuesToCsvAsync(issues, Path.Combine(GetOutputDirectory(), "requirements_latest.csv"));
            Console.WriteLine($"已保存 CSV: {csvPath}");
        }

        if (ShouldPersistToStorageApi(target) && _httpRepository?.IsEnabled == true)
        {
            var storageResult = await _httpRepository.UpsertIssuesAsync(issues, source);
            Console.WriteLine($"已写入 HTTP Storage: {storageResult.WrittenCount}");

            var skippedCount = storageResult.SkippedMissingKeyCount + storageResult.SkippedDuplicateCount;
            if (skippedCount > 0)
            {
                Console.WriteLine($"HTTP Storage 跳过: {skippedCount}（缺少主键: {storageResult.SkippedMissingKeyCount}，重复: {storageResult.SkippedDuplicateCount}）");
            }
        }

        await SaveFetchStateAsync(issues, source, jsonPath, csvPath);
    }

    private static async Task SaveFetchStateAsync(List<IssueModel> issues, string source, string? jsonPath, string? csvPath)
    {
        var latestFetched = issues
            .Select(issue => issue.UpdateTime ?? issue.CreateTime)
            .Select(value => TryParseDateTime(value, out var parsed) ? parsed : (DateTime?)null)
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToList();

        var latestTime = latestFetched.Count == 0 ? (DateTime?)null : latestFetched.Max();
        if (TryParseDateTime(_fetchState.LastUpdateTime, out var existing) && (!latestTime.HasValue || existing > latestTime.Value))
        {
            latestTime = existing;
        }

        _fetchState.LastUpdateTime = latestTime?.ToString("yyyy-MM-dd HH:mm:ss");
        _fetchState.LastSource = source;
        _fetchState.LastJsonPath = jsonPath ?? _fetchState.LastJsonPath;
        _fetchState.LastCsvPath = csvPath ?? _fetchState.LastCsvPath;
        _fetchState.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var statePath = Path.Combine(GetOutputDirectory(), "fetch_state.json");
        Directory.CreateDirectory(Path.GetDirectoryName(statePath)!);
        await File.WriteAllTextAsync(statePath, JsonConvert.SerializeObject(_fetchState, Formatting.Indented));

        if (!string.IsNullOrWhiteSpace(_fetchState.LastUpdateTime))
        {
            Console.WriteLine($"已记录最后更新时间: {_fetchState.LastUpdateTime}");
        }
    }

    private static DateTime ResolveStartTime()
    {
        if (TryParseDateTime(_fetchState.LastUpdateTime, out var lastTime))
        {
            var nextStartTime = lastTime.AddSeconds(1);
            Console.WriteLine($"使用上次最后更新时间+1秒作为开始时间: {nextStartTime:yyyy-MM-dd HH:mm:ss}");
            return nextStartTime;
        }

        return _interactiveOptions!.DefaultStartTime ?? DateTime.Today.AddDays(-7);
    }

    private static DateTime ResolveEndTime()
    {
        return TryParseDateTime(_fetchState.LastUpdateTime, out _) ? DateTime.Now : (_interactiveOptions!.DefaultEndTime ?? DateTime.Now);
    }

    private static string ResolvePersistTarget()
    {
        var target = (_outputOptions?.DefaultFormat ?? "json").Trim().ToLowerInvariant();
        if (target == "mysql" || target == "http") return "json+http";
        if (target == "csv+mysql") return "csv+http";
        if (target == "json+mysql") return "json+http";
        if (target is "csv" or "csv+http" or "json+http") return target;
        return "json";
    }

    private static bool ShouldPersistToStorageApi(string target) =>
        target.Contains("http", StringComparison.OrdinalIgnoreCase);

    private static FetchState LoadFetchState()
    {
        var path = Path.Combine(GetOutputDirectory(), "fetch_state.json");
        if (!File.Exists(path)) return new FetchState();
        try { return JsonConvert.DeserializeObject<FetchState>(File.ReadAllText(path)) ?? new FetchState(); }
        catch { return new FetchState(); }
    }

    private static async Task WriteErrorLogAsync(string source, Exception exception)
    {
        try
        {
            var outputDirectory = GetOutputDirectory();
            Directory.CreateDirectory(outputDirectory);

            var logPath = Path.Combine(outputDirectory, $"error_{DateTime.Now:yyyyMMdd}.log");
            var logEntry = string.Join(
                Environment.NewLine,
                [
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Source: {source}",
                    exception.ToString(),
                    new string('-', 80),
                    string.Empty
                ]);

            await File.AppendAllTextAsync(logPath, logEntry);
        }
        catch
        {
            Console.WriteLine("写入错误日志失败。");
        }
    }

    private static bool HasConfiguredTimeDefaults() =>
        !string.IsNullOrWhiteSpace(_configuration?["Interactive:DefaultTimeType"]) ||
        !string.IsNullOrWhiteSpace(_configuration?["Interactive:DefaultStartTime"]) ||
        !string.IsNullOrWhiteSpace(_configuration?["Interactive:DefaultEndTime"]) ||
        !string.IsNullOrWhiteSpace(_configuration?["Interactive:DefaultMaxRecords"]) ||
        !string.IsNullOrWhiteSpace(_configuration?["Interactive:DefaultIncludeDetails"]) ||
        !string.IsNullOrWhiteSpace(_configuration?["JzDevOps:DefaultProjectId"]);

    private static string GetOutputDirectory() => !string.IsNullOrWhiteSpace(_outputOptions?.OutputDirectory) ? Path.GetFullPath(_outputOptions.OutputDirectory) : AppContext.BaseDirectory;
    private static string? GetConfigPath(string[] args) => args.SkipWhile(arg => !string.Equals(arg, "--config", StringComparison.OrdinalIgnoreCase)).Skip(1).FirstOrDefault();
    private static string Prompt(string label) { Console.Write($"{label}: "); return Console.ReadLine()?.Trim() ?? string.Empty; }
    private static string NormalizeTimeType(string? value) => string.Equals(value, "create", StringComparison.OrdinalIgnoreCase) ? "create" : "update";
    private static bool ParseBool(string? value, bool fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim().ToLowerInvariant() is "y" or "yes" or "true" or "1";
    private static string GetString(string key, string fallback) => string.IsNullOrWhiteSpace(_configuration?[key]) ? fallback : _configuration[key]!;
    private static string? GetNullableString(string key) => string.IsNullOrWhiteSpace(_configuration?[key]) ? null : _configuration[key];
    private static int GetInt(string key, int fallback) => int.TryParse(_configuration?[key], out var value) ? value : fallback;
    private static int? GetNullableInt(string key) => int.TryParse(_configuration?[key], out var value) ? value : null;
    private static bool GetBool(string key, bool fallback) => bool.TryParse(_configuration?[key], out var value) ? value : fallback;
    private static DateTime? GetNullableDateTime(string key) => TryParseDateTime(_configuration?[key], out var value) ? value : null;

    private static bool TryParseDateTime(string? value, out DateTime result)
    {
        if (DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out result)) return true;
        if (DateTime.TryParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out result)) return true;
        if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result)) return true;
        return false;
    }

    private static string ReadPassword()
    {
        var chars = new Stack<char>();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); break; }
            if (key.Key == ConsoleKey.Backspace) { if (chars.Count > 0) chars.Pop(); continue; }
            chars.Push(key.KeyChar);
        }
        return new string(chars.Reverse().ToArray());
    }

    private static string Truncate(string? value, int maxLength) => string.IsNullOrWhiteSpace(value) || value.Length <= maxLength ? value ?? string.Empty : value[..maxLength] + "...";
}

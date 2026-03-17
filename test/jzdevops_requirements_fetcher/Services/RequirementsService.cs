using System.Collections.Concurrent;
using System.Text;
using JzDevOpsRequirements.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JzDevOpsRequirements.Services;

public class RequirementsService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _globalSearchEndpoint;
    private readonly string _searchIssueEndpoint;
    private readonly string _issueDetailEndpoint;
    private readonly int _defaultPageSize;
    private readonly int _maxPageSize;
    private readonly int _detailConcurrency;

    public RequirementsService(
        HttpClient httpClient,
        string baseUrl,
        string globalSearchEndpoint,
        string searchIssueEndpoint,
        string issueDetailEndpoint,
        int defaultPageSize = 20,
        int maxPageSize = 100,
        int detailConcurrency = 4)
    {
        _httpClient = httpClient;
        _baseUrl = baseUrl.TrimEnd('/');
        _globalSearchEndpoint = globalSearchEndpoint;
        _searchIssueEndpoint = searchIssueEndpoint;
        _issueDetailEndpoint = issueDetailEndpoint;
        _defaultPageSize = defaultPageSize;
        _maxPageSize = maxPageSize;
        _detailConcurrency = Math.Max(1, detailConcurrency);
    }

    public async Task<List<ProjectSummary>> SearchProjectsByKeywordAsync(
        string keyword,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return new List<ProjectSummary>();
        }

        try
        {
            var apiResponse = await PostFormAsync<List<IssueModel>>(
                _globalSearchEndpoint,
                new Dictionary<string, string?>
                {
                    ["module"] = "1",
                    ["keyword"] = keyword.Trim()
                },
                cancellationToken);

            if (apiResponse?.IsSuccess != true || apiResponse.Data == null)
            {
                Console.WriteLine($"项目搜索失败: {apiResponse?.Message ?? "接口未返回成功状态"}");
                return new List<ProjectSummary>();
            }

            return apiResponse.Data
                .Where(issue => !string.IsNullOrWhiteSpace(issue.ProjectId) ||
                                !string.IsNullOrWhiteSpace(issue.ProjectAs) ||
                                !string.IsNullOrWhiteSpace(issue.ProjectName))
                .GroupBy(
                    issue => issue.ProjectId ?? issue.ProjectAs ?? issue.ProjectName ?? string.Empty,
                    StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    var first = group.First();
                    return new ProjectSummary
                    {
                        ProjectId = first.ProjectId,
                        ProjectAs = first.ProjectAs,
                        ProjectName = first.ProjectName,
                        SampleIssueId = first.Id,
                        SampleIssueNum = first.IssueNum,
                        SampleTitle = first.Title
                    };
                })
                .OrderBy(project => project.ProjectAs ?? project.ProjectName ?? project.ProjectId, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"项目搜索异常: {ex.Message}");
            return new List<ProjectSummary>();
        }
    }

    public async Task<PagedResult<IssueModel>?> SearchIssuesAsync(
        IssueSearchFilter filter,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedFilter = filter.Normalize(_defaultPageSize, _maxPageSize);
            var apiResponse = await PostFormAsync<PagedResult<IssueModel>>(
                _searchIssueEndpoint,
                ToFormValues(normalizedFilter),
                cancellationToken);

            if (apiResponse?.IsSuccess == true)
            {
                if (apiResponse.Data != null &&
                    apiResponse.Data.TotalCount > 0 &&
                    (apiResponse.Data.List == null || apiResponse.Data.List.Count == 0))
                {
                    Console.WriteLine("需求查询接口返回了总数，但当前请求没有拿到列表数据，说明分页或过滤参数还需要继续对齐。");
                }

                return apiResponse.Data;
            }

            Console.WriteLine($"查询需求失败: {apiResponse?.Message ?? "接口未返回成功状态"}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询需求异常: {ex.Message}");
            return null;
        }
    }

    public async Task<IssueModel?> GetIssueByIdAsync(
        string issueId,
        string? projectId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedIssueId = issueId?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedIssueId))
        {
            return null;
        }

        try
        {
            if (normalizedIssueId.All(char.IsDigit))
            {
                var detail = await GetIssueDetailByNumericIdAsync(normalizedIssueId, projectId, cancellationToken);
                if (detail != null)
                {
                    return detail;
                }
            }

            var globalSearchResult = await SearchIssueFromGlobalSearchAsync(normalizedIssueId, cancellationToken);
            if (globalSearchResult != null)
            {
                var detail = await GetIssueDetailByNumericIdAsync(globalSearchResult.Id, globalSearchResult.ProjectId, cancellationToken);
                return detail ?? globalSearchResult;
            }

            var searchResult = await SearchIssuesAsync(
                BuildIssueLookupFilter(normalizedIssueId, projectId),
                cancellationToken);

            var issue = searchResult?.List.FirstOrDefault(item =>
                item.Id.Equals(normalizedIssueId, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.IssueNum, NormalizeIssueNumber(normalizedIssueId), StringComparison.OrdinalIgnoreCase) ||
                string.Equals($"{item.ProjectAs}-{item.IssueNum}", normalizedIssueId, StringComparison.OrdinalIgnoreCase));

            if (issue == null)
            {
                return null;
            }

            var detailedIssue = await GetIssueDetailByNumericIdAsync(issue.Id, issue.ProjectId, cancellationToken);
            return detailedIssue ?? issue;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询需求详情异常: {ex.Message}");
            return null;
        }
    }

    public Task<PagedResult<IssueModel>?> GetIssuesByTimeRangeAsync(
        DateTime startTime,
        DateTime endTime,
        string timeType = "create",
        string? projectId = null,
        int pageNo = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var dateField = string.Equals(timeType, "update", StringComparison.OrdinalIgnoreCase) ? "updateDate" : "createDate";
        var filter = new IssueSearchFilter
        {
            ProjectId = projectId,
            Page = pageNo,
            Size = pageSize,
            SortField = dateField,
            SortOrder = "descend",
            AdvancedQuery = BuildDateRangeAdvancedQuery(dateField, startTime, endTime)
        };

        return SearchIssuesAsync(filter, cancellationToken);
    }

    public Task<List<IssueModel>> GetAllIssuesByTimeRangeAsync(
        DateTime startTime,
        DateTime endTime,
        string timeType = "create",
        string? projectId = null,
        int maxRecords = 500,
        bool includeDetails = true,
        CancellationToken cancellationToken = default)
    {
        return GetAllIssuesAsync(
            pageNo => GetIssuesByTimeRangeAsync(startTime, endTime, timeType, projectId, pageNo, _maxPageSize, cancellationToken),
            maxRecords,
            includeDetails,
            cancellationToken);
    }

    public Task<List<IssueModel>> SearchAllIssuesByKeywordAsync(
        string keyword,
        string? projectId = null,
        string? status = null,
        int maxRecords = 200,
        bool includeDetails = true,
        CancellationToken cancellationToken = default)
    {
        return GetAllIssuesAsync(
            pageNo => SearchIssuesAsync(
                new IssueSearchFilter
                {
                    Keyword = keyword,
                    ProjectId = projectId,
                    Status = status,
                    Page = pageNo,
                    Size = _maxPageSize,
                    SortField = "updateDate",
                    SortOrder = "descend"
                },
                cancellationToken),
            maxRecords,
            includeDetails,
            cancellationToken);
    }

    public async Task<List<IssueModel>> GetIssuesByIdsAsync(
        IEnumerable<string> issueIds,
        string? projectId = null,
        CancellationToken cancellationToken = default)
    {
        var cleanedIds = issueIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (cleanedIds.Count == 0)
        {
            return new List<IssueModel>();
        }

        var result = new ConcurrentBag<IssueModel>();
        using var throttler = new SemaphoreSlim(_detailConcurrency);

        var tasks = cleanedIds.Select(async id =>
        {
            await throttler.WaitAsync(cancellationToken);
            try
            {
                var issue = await GetIssueByIdAsync(id, projectId, cancellationToken);
                if (issue != null)
                {
                    result.Add(issue);
                }
            }
            finally
            {
                throttler.Release();
            }
        });

        await Task.WhenAll(tasks);
        return result.OrderBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task<List<IssueModel>> HydrateIssueDetailsAsync(
        IEnumerable<IssueModel> issues,
        CancellationToken cancellationToken = default)
    {
        var sourceIssues = issues
            .Where(issue => !string.IsNullOrWhiteSpace(issue.StorageKey))
            .GroupBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToList();

        if (sourceIssues.Count == 0)
        {
            return new List<IssueModel>();
        }

        var detailedIssues = new ConcurrentBag<IssueModel>();
        using var throttler = new SemaphoreSlim(_detailConcurrency);

        var tasks = sourceIssues.Select(async issue =>
        {
            await throttler.WaitAsync(cancellationToken);
            try
            {
                var detailedIssue = await GetIssueByIdAsync(issue.StorageKey, issue.ProjectId, cancellationToken) ?? issue;
                detailedIssues.Add(MergeIssue(issue, detailedIssue));
            }
            finally
            {
                throttler.Release();
            }
        });

        await Task.WhenAll(tasks);

        return detailedIssues
            .GroupBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<string> SaveIssuesToFileAsync(List<IssueModel> issues, string? filePath = null)
    {
        filePath ??= Path.Combine(AppContext.BaseDirectory, $"requirements_{DateTime.Now:yyyyMMdd_HHmmss}.json");

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var exportIssues = issues.Select(BuildExportIssueJson).ToList();
        var json = JsonConvert.SerializeObject(exportIssues, Formatting.Indented);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        return filePath;
    }

    public async Task<string> SaveIssuesToCsvAsync(List<IssueModel> issues, string? filePath = null)
    {
        filePath ??= Path.Combine(AppContext.BaseDirectory, $"requirements_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var builder = new StringBuilder();
        builder.AppendLine("ID,编号,项目,标题,类型,优先级,状态,经办人,报告人,模块,迭代,创建时间,更新时间,关闭时间,故事点,预估工时,实际工时,描述");

        foreach (var issue in issues)
        {
            builder.AppendLine(string.Join(",",
                CsvEscape(issue.Id),
                CsvEscape(issue.IssueNum ?? string.Empty),
                CsvEscape(issue.DisplayProjectName),
                CsvEscape(issue.Title),
                CsvEscape(issue.IssueTypeName ?? issue.IssueType ?? string.Empty),
                CsvEscape(issue.PriorityName ?? issue.Priority ?? string.Empty),
                CsvEscape(issue.StatusName ?? issue.Status ?? string.Empty),
                CsvEscape(issue.HandlerName ?? issue.Handler ?? string.Empty),
                CsvEscape(issue.ReporterName ?? issue.Reporter ?? string.Empty),
                CsvEscape(issue.Module ?? string.Empty),
                CsvEscape(issue.Iteration ?? string.Empty),
                CsvEscape(issue.CreateTime ?? string.Empty),
                CsvEscape(issue.UpdateTime ?? string.Empty),
                CsvEscape(issue.CloseTime ?? string.Empty),
                issue.StoryPoint?.ToString() ?? string.Empty,
                issue.EstimateHour?.ToString() ?? string.Empty,
                issue.ActualHour?.ToString() ?? string.Empty,
                CsvEscape(issue.DescriptionText ?? string.Empty)));
        }

        await File.WriteAllTextAsync(filePath, builder.ToString(), new UTF8Encoding(true));
        return filePath;
    }

    private async Task<List<IssueModel>> GetAllIssuesAsync(
        Func<int, Task<PagedResult<IssueModel>?>> pageLoader,
        int maxRecords,
        bool includeDetails,
        CancellationToken cancellationToken)
    {
        var allIssues = new List<IssueModel>();
        var pageNo = 1;
        var safeMaxRecords = maxRecords <= 0 ? _defaultPageSize : maxRecords;

        while (!cancellationToken.IsCancellationRequested)
        {
            var page = await pageLoader(pageNo);
            if (page?.List == null || page.List.Count == 0)
            {
                break;
            }

            allIssues.AddRange(page.List);
            Console.WriteLine($"已获取 {allIssues.Count} / {page.TotalCount} 条，第 {pageNo}/{Math.Max(page.TotalPages, 1)} 页");

            if (allIssues.Count >= safeMaxRecords || pageNo >= page.TotalPages)
            {
                break;
            }

            pageNo++;
            await Task.Delay(150, cancellationToken);
        }

        var distinctIssues = allIssues
            .GroupBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Take(safeMaxRecords)
            .ToList();

        return includeDetails
            ? await HydrateIssueDetailsAsync(distinctIssues, cancellationToken)
            : distinctIssues;
    }

    private async Task<IssueModel?> GetIssueDetailByNumericIdAsync(
        string issueId,
        string? projectId,
        CancellationToken cancellationToken)
    {
        var apiResponse = await PostFormAsync<IssueModel>(
            _issueDetailEndpoint,
            new Dictionary<string, string?>
            {
                ["id"] = issueId,
                ["projectId"] = projectId
            },
            cancellationToken);

        return apiResponse?.IsSuccess == true &&
               apiResponse.Data != null &&
               !string.IsNullOrWhiteSpace(apiResponse.Data.StorageKey)
            ? apiResponse.Data
            : null;
    }

    private async Task<IssueModel?> SearchIssueFromGlobalSearchAsync(
        string keyword,
        CancellationToken cancellationToken)
    {
        var apiResponse = await PostFormAsync<List<IssueModel>>(
            _globalSearchEndpoint,
            new Dictionary<string, string?>
            {
                ["module"] = "1",
                ["keyword"] = keyword
            },
            cancellationToken);

        if (apiResponse?.IsSuccess != true || apiResponse.Data == null)
        {
            return null;
        }

        var normalizedIssueNum = NormalizeIssueNumber(keyword);
        return apiResponse.Data.FirstOrDefault(issue =>
            issue.Id.Equals(keyword, StringComparison.OrdinalIgnoreCase) ||
            string.Equals($"{issue.ProjectAs}-{issue.IssueNum}", keyword, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(issue.IssueNum, normalizedIssueNum, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<ApiResponse<T>?> PostAsync<T>(string endpoint, object requestBody, CancellationToken cancellationToken)
    {
        var payload = JsonConvert.SerializeObject(requestBody);
        var requestUrl = ApiUrlBuilder.Combine(_baseUrl, endpoint);
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"接口调用失败: {(int)response.StatusCode} {response.ReasonPhrase}");
        }

        return ApiResponseReader.Deserialize<ApiResponse<T>>(response, responseText, requestUrl);
    }

    private async Task<ApiResponse<T>?> PostFormAsync<T>(
        string endpoint,
        IDictionary<string, string?> requestBody,
        CancellationToken cancellationToken)
    {
        var requestUrl = ApiUrlBuilder.Combine(_baseUrl, endpoint);
        using var content = new FormUrlEncodedContent(
            requestBody
                .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
                .ToDictionary(pair => pair.Key, pair => pair.Value ?? string.Empty));
        using var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"接口调用失败: {(int)response.StatusCode} {response.ReasonPhrase}");
        }

        return ApiResponseReader.Deserialize<ApiResponse<T>>(response, responseText, requestUrl);
    }

    private static IssueModel MergeIssue(IssueModel source, IssueModel detail)
    {
        if (string.IsNullOrWhiteSpace(detail.Id))
        {
            detail.Id = source.Id;
        }

        detail.IssueNum ??= source.IssueNum;
        detail.ProjectAs ??= source.ProjectAs;
        detail.ProjectId ??= source.ProjectId;
        detail.ProductId ??= source.ProductId;
        detail.ProjectName ??= source.ProjectName;
        detail.Title = string.IsNullOrWhiteSpace(detail.Title) ? source.Title : detail.Title;
        detail.IssueType ??= source.IssueType;
        detail.IssueTypeName ??= source.IssueTypeName;
        detail.Priority ??= source.Priority;
        detail.PriorityName ??= source.PriorityName;
        detail.Status ??= source.Status;
        detail.StatusName ??= source.StatusName;
        detail.Handler ??= source.Handler;
        detail.HandlerName ??= source.HandlerName;
        detail.Reporter ??= source.Reporter;
        detail.ReporterName ??= source.ReporterName;
        detail.Module ??= source.Module;
        detail.Iteration ??= source.Iteration;
        detail.CreateTime ??= source.CreateTime;
        detail.UpdateTime ??= source.UpdateTime;
        detail.CloseTime ??= source.CloseTime;
        detail.Description ??= source.Description;
        detail.StoryPoint ??= source.StoryPoint;
        detail.EstimateHour ??= source.EstimateHour;
        detail.ActualHour ??= source.ActualHour;
        detail.ProductName ??= source.ProductName;
        return detail;
    }

    private static IssueSearchFilter BuildIssueLookupFilter(string issueId, string? projectId)
    {
        var filter = new IssueSearchFilter
        {
            ProjectId = projectId,
            Page = 1,
            Size = 10,
            SortField = "updateDate",
            SortOrder = "descend"
        };

        if (TrySplitIssueNumber(issueId, out _, out var issueNum))
        {
            filter.IssueNum = issueNum;
            return filter;
        }

        if (issueId.All(char.IsDigit))
        {
            filter.IssueNum = issueId;
            return filter;
        }

        filter.Keyword = issueId;
        return filter;
    }

    private static bool TrySplitIssueNumber(string value, out string projectAs, out string issueNum)
    {
        projectAs = string.Empty;
        issueNum = string.Empty;

        var index = value.LastIndexOf("-", StringComparison.Ordinal);
        if (index <= 0 || index == value.Length - 1)
        {
            return false;
        }

        var issuePart = value[(index + 1)..].Trim();
        if (!issuePart.All(char.IsDigit))
        {
            return false;
        }

        projectAs = value[..index].Trim();
        issueNum = issuePart;
        return !string.IsNullOrWhiteSpace(projectAs);
    }

    private static string BuildDateRangeAdvancedQuery(string fieldName, DateTime startTime, DateTime endTime)
    {
        return JsonConvert.SerializeObject(new[]
        {
            new AdvancedQueryCondition
            {
                Name = fieldName,
                Value = $"{ToSolrUtcString(startTime)} TO {ToSolrUtcString(endTime)}"
            }
        });
    }

    private static string ToSolrUtcString(DateTime value)
    {
        var local = value.Kind switch
        {
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Local),
            DateTimeKind.Utc => value.ToLocalTime(),
            _ => value
        };

        return local.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
    }

    private static Dictionary<string, string?> ToFormValues(IssueSearchFilter filter)
    {
        var values = new Dictionary<string, string?>
        {
            ["appId"] = filter.AppId.ToString(),
            ["projectId"] = filter.ProjectId,
            ["issueNum"] = NormalizeIssueNumber(filter.IssueNum),
            ["issueType"] = filter.IssueType,
            ["status"] = filter.Status,
            ["priority"] = filter.Priority,
            ["assignee"] = filter.Assignee,
            ["reporter"] = filter.Reporter,
            ["versionId"] = filter.VersionId,
            ["directoryId"] = filter.DirectoryId,
            ["parentId"] = filter.ParentId,
            ["page"] = filter.Page.ToString(),
            ["size"] = filter.Size.ToString(),
            ["sortField"] = filter.SortField,
            ["sortOrder"] = filter.SortOrder,
            ["advancedQuery"] = filter.AdvancedQuery,
            ["filter"] = filter.Filter,
            ["field"] = filter.Field,
            ["extraQueryField"] = filter.ExtraQueryField,
            ["extraQueryFilterOptions"] = filter.ExtraQueryFilterOptions
        };

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            values["keywords"] = filter.Keyword.Trim();
        }

        return values;
    }

    private static JObject BuildExportIssueJson(IssueModel issue)
    {
        var exportIssue = JObject.FromObject(issue);
        exportIssue["description"] = issue.DescriptionText == null
            ? JValue.CreateNull()
            : new JValue(issue.DescriptionText);

        if (!string.IsNullOrWhiteSpace(issue.DescriptionHtmlSanitized))
        {
            exportIssue["descriptionHtml"] = issue.DescriptionHtmlSanitized;
        }
        else
        {
            exportIssue.Remove("descriptionHtml");
        }

        return exportIssue;
    }

    private static string? NormalizeIssueNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return TrySplitIssueNumber(value.Trim(), out _, out var issueNum)
            ? issueNum
            : value.Trim();
    }

    private static string CsvEscape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}

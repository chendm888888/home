using System.Net.Http.Headers;
using System.Text;
using JzDevOpsRequirements.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JzDevOpsRequirements.Services;

public class HttpIssueRepository
{
    private readonly HttpClient _httpClient;
    private readonly StorageApiOptions _options;
    private bool _healthChecked;

    public sealed class UpsertResult
    {
        public int InputCount { get; init; }
        public int WrittenCount { get; set; }
        public int SkippedMissingKeyCount { get; init; }
        public int SkippedDuplicateCount { get; init; }
    }

    public HttpIssueRepository(HttpClient httpClient, StorageApiOptions options)
    {
        _httpClient = httpClient;
        _options = options;

        if (Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var baseUri))
        {
            _httpClient.BaseAddress = baseUri;
        }

        _httpClient.Timeout = TimeSpan.FromSeconds(Math.Max(5, options.TimeoutSeconds));
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public bool IsEnabled => _options.Enabled && Uri.TryCreate(_options.BaseUrl, UriKind.Absolute, out _);

    public async Task<UpsertResult> UpsertIssuesAsync(
        IEnumerable<IssueModel> issues,
        string source,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled)
        {
            return new UpsertResult();
        }

        var inputRows = issues.ToList();
        var rowsWithKeys = inputRows
            .Where(issue => !string.IsNullOrWhiteSpace(issue.StorageKey))
            .ToList();

        var rows = rowsWithKeys
            .GroupBy(issue => issue.StorageKey, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToList();

        var result = new UpsertResult
        {
            InputCount = inputRows.Count,
            SkippedMissingKeyCount = inputRows.Count - rowsWithKeys.Count,
            SkippedDuplicateCount = rowsWithKeys.Count - rows.Count
        };

        if (rows.Count == 0)
        {
            return result;
        }

        await EnsureAvailableAsync(cancellationToken);

        var syncedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var affected = 0;

        foreach (var issue in rows)
        {
            await InsertAsync(BuildPayload(issue, source, syncedAt), cancellationToken);
            affected++;
        }

        result.WrittenCount = affected;
        return result;
    }

    private async Task EnsureAvailableAsync(CancellationToken cancellationToken)
    {
        if (_healthChecked)
        {
            return;
        }

        using var response = await _httpClient.GetAsync(NormalizePath(_options.HealthEndpoint), cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Storage API health check failed: {(int)response.StatusCode} {body}");
        }

        var token = string.IsNullOrWhiteSpace(body) ? null : JToken.Parse(body);
        var status = token?["status"]?.ToString();
        if (!string.Equals(status, "ok", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Storage API is unavailable: {body}");
        }

        _healthChecked = true;
    }

    private async Task InsertAsync(IReadOnlyDictionary<string, object?> payload, CancellationToken cancellationToken)
    {
        using var content = new StringContent(
            JsonConvert.SerializeObject(new { data = payload }),
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.PostAsync(BuildTablePath(), content, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Storage API insert failed: {(int)response.StatusCode} {body}");
        }
    }

    private string BuildTablePath()
    {
        var dataEndpointBase = NormalizePath(_options.DataEndpointBase).TrimEnd('/');
        return $"{dataEndpointBase}/{Uri.EscapeDataString(_options.TableName)}";
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "/";
        }

        return path.StartsWith("/", StringComparison.Ordinal) ? path : "/" + path;
    }

    private static IReadOnlyList<JObject> ParseRows(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<JObject>();
        }

        var token = JToken.Parse(json);
        if (token is JArray array)
        {
            return array.OfType<JObject>().ToList();
        }

        var candidate = token["data"] ?? token["items"] ?? token["list"];
        if (candidate is JArray wrappedArray)
        {
            return wrappedArray.OfType<JObject>().ToList();
        }

        return Array.Empty<JObject>();
    }

    private static Dictionary<string, object?> BuildPayload(IssueModel issue, string source, string syncedAt)
    {
        return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["issue_id"] = issue.StorageKey,
            ["issue_num"] = issue.IssueNum,
            ["project_id"] = issue.ProjectId,
            ["product_id"] = issue.EffectiveProductId,
            ["project_name"] = issue.ProjectName,
            ["project_code"] = issue.ProjectAs,
            ["title"] = Truncate(issue.Title, 500) ?? string.Empty,
            ["issue_type"] = issue.IssueType,
            ["issue_type_name"] = issue.IssueTypeName,
            ["priority"] = issue.Priority,
            ["priority_name"] = issue.PriorityName,
            ["status"] = issue.Status,
            ["status_name"] = issue.StatusName,
            ["handler"] = issue.Handler,
            ["handler_name"] = issue.HandlerName,
            ["reporter"] = issue.Reporter,
            ["reporter_name"] = issue.ReporterName,
            ["module_name"] = issue.Module,
            ["iteration_name"] = issue.Iteration,
            ["product_name"] = issue.ProductName,
            ["description_text"] = issue.DescriptionText,
            ["story_point"] = issue.StoryPoint,
            ["estimate_hour"] = issue.EstimateHour,
            ["actual_hour"] = issue.ActualHour,
            ["create_time"] = NormalizeDateTime(issue.CreateTime),
            ["update_time"] = NormalizeDateTime(issue.UpdateTime),
            ["close_time"] = NormalizeDateTime(issue.CloseTime),
            ["raw_json"] = JsonConvert.SerializeObject(issue),
            ["source"] = source,
            ["synced_at"] = syncedAt
        };
    }

    private static string? NormalizeDateTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateTime.TryParse(value, out var dateTime)
            ? dateTime.ToString("yyyy-MM-dd HH:mm:ss")
            : value;
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length <= maxLength)
        {
            return value;
        }

        return value[..maxLength];
    }
}

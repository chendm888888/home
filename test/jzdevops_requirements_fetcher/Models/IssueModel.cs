using System.Net;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JzDevOpsRequirements.Models;

public class IssueModel
{
    private static readonly Regex HtmlBreakRegex = new(@"<(br\s*/?|/p|/div|/li)>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlListItemRegex = new(@"<li\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlInlineImageRegex = new(@"<img\b[^>]*\bsrc\s*=\s*[""']data:image\/[^""']+[""'][^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlImageRegex = new(@"<img\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlEmptyParagraphRegex = new(@"<(p|div)\b[^>]*>\s*(?:<br\s*/?>|&nbsp;|\s)*</\1>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex HtmlTagRegex = new(@"<[^>]+>", RegexOptions.Compiled);
    private static readonly Regex MultiLineRegex = new(@"\n{3,}", RegexOptions.Compiled);

    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("issueNum")]
    public string? IssueNum { get; set; }

    [JsonProperty("projectAs")]
    public string? ProjectAs { get; set; }

    [JsonProperty("projectId")]
    public string? ProjectId { get; set; }

    [JsonProperty("productId")]
    public string? ProductId { get; set; }

    [JsonProperty("projectName")]
    public string? ProjectName { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("issueType")]
    public string? IssueType { get; set; }

    [JsonProperty("issueTypeName")]
    public string? IssueTypeName { get; set; }

    [JsonProperty("priority")]
    public string? Priority { get; set; }

    [JsonProperty("priorityName")]
    public string? PriorityName { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("statusName")]
    public string? StatusName { get; set; }

    [JsonProperty("handler")]
    public string? Handler { get; set; }

    [JsonProperty("assignee")]
    private string? AssigneeAlias
    {
        set
        {
            if (string.IsNullOrWhiteSpace(Handler))
            {
                Handler = value;
            }
        }
    }

    [JsonProperty("handlerName")]
    public string? HandlerName { get; set; }

    [JsonProperty("assigneeName")]
    private string? AssigneeNameAlias
    {
        set
        {
            if (string.IsNullOrWhiteSpace(HandlerName))
            {
                HandlerName = value;
            }
        }
    }

    [JsonProperty("reporter")]
    public string? Reporter { get; set; }

    [JsonProperty("reporterName")]
    public string? ReporterName { get; set; }

    [JsonProperty("module")]
    public string? Module { get; set; }

    [JsonProperty("moduleName")]
    private string? ModuleNameAlias
    {
        set
        {
            if (string.IsNullOrWhiteSpace(Module))
            {
                Module = value;
            }
        }
    }

    [JsonProperty("iteration")]
    public string? Iteration { get; set; }

    [JsonProperty("createTime")]
    public string? CreateTime { get; set; }

    [JsonProperty("createDate")]
    private JToken? CreateDateAlias
    {
        set => CreateTime ??= NormalizeDateValue(value);
    }

    [JsonProperty("updateTime")]
    public string? UpdateTime { get; set; }

    [JsonProperty("updateDate")]
    private JToken? UpdateDateAlias
    {
        set => UpdateTime ??= NormalizeDateValue(value);
    }

    [JsonProperty("closeTime")]
    public string? CloseTime { get; set; }

    [JsonProperty("closeDate")]
    private JToken? CloseDateAlias
    {
        set => CloseTime ??= NormalizeDateValue(value);
    }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("description_")]
    private string? DescriptionFallback
    {
        set
        {
            if (string.IsNullOrWhiteSpace(Description))
            {
                Description = value;
            }
        }
    }

    [JsonProperty("storyPoint")]
    public decimal? StoryPoint { get; set; }

    [JsonProperty("estimateHour")]
    public decimal? EstimateHour { get; set; }

    [JsonProperty("actualHour")]
    public decimal? ActualHour { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonExtensionData]
    public IDictionary<string, JToken>? ExtensionData { get; set; }

    [JsonIgnore]
    public string StorageKey => !string.IsNullOrWhiteSpace(Id) ? Id : IssueNum ?? string.Empty;

    [JsonIgnore]
    public string DisplayProjectName => ProjectName ?? ProjectAs ?? ProjectId ?? string.Empty;

    [JsonIgnore]
    public string EffectiveProductId => ProductId ?? ProjectId ?? string.Empty;

    [JsonIgnore]
    public string? DescriptionText => NormalizeDescription(Description);

    [JsonIgnore]
    public string? DescriptionHtmlSanitized => SanitizeDescriptionHtml(Description);

    private static string? NormalizeDateValue(JToken? token)
    {
        if (token == null || token.Type == JTokenType.Null)
        {
            return null;
        }

        if (token.Type == JTokenType.Integer && token.Value<long?>() is long milliseconds)
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        return token.ToString();
    }

    private static string? NormalizeDescription(string? value)
    {
        var sanitizedHtml = SanitizeDescriptionHtml(value);
        if (string.IsNullOrWhiteSpace(sanitizedHtml))
        {
            return null;
        }

        var text = WebUtility.HtmlDecode(sanitizedHtml);
        text = text.Replace('\u00A0', ' ');
        text = HtmlBreakRegex.Replace(text, "\n");
        text = HtmlListItemRegex.Replace(text, "- ");
        text = HtmlTagRegex.Replace(text, string.Empty);
        text = text.Replace("\r\n", "\n").Replace('\r', '\n');
        text = MultiLineRegex.Replace(text, "\n\n");
        text = string.Join(
            Environment.NewLine,
            text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }

    private static string? SanitizeDescriptionHtml(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var html = value.Trim();
        html = HtmlInlineImageRegex.Replace(html, "<span>[图片]</span>");
        html = HtmlImageRegex.Replace(html, "<span>[图片]</span>");
        html = html.Replace("&nbsp;", " ", StringComparison.OrdinalIgnoreCase);
        html = HtmlEmptyParagraphRegex.Replace(html, string.Empty);

        return string.IsNullOrWhiteSpace(html) ? null : html.Trim();
    }
}

public class IssueSearchFilter
{
    [JsonProperty("appId")]
    public int AppId { get; set; } = 1;

    [JsonProperty("projectId")]
    public string? ProjectId { get; set; }

    [JsonProperty("keyword")]
    public string? Keyword { get; set; }

    [JsonProperty("issueNum")]
    public string? IssueNum { get; set; }

    [JsonProperty("issueType")]
    public string? IssueType { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("priority")]
    public string? Priority { get; set; }

    [JsonProperty("handler")]
    public string? Handler { get; set; }

    [JsonProperty("assignee")]
    public string? Assignee
    {
        get => Handler;
        set => Handler = value;
    }

    [JsonProperty("reporter")]
    public string? Reporter { get; set; }

    [JsonProperty("versionId")]
    public string? VersionId { get; set; }

    [JsonProperty("directoryId")]
    public string? DirectoryId { get; set; }

    [JsonProperty("parentId")]
    public string? ParentId { get; set; }

    [JsonProperty("createTimeStart")]
    public string? CreateTimeStart { get; set; }

    [JsonProperty("createTimeEnd")]
    public string? CreateTimeEnd { get; set; }

    [JsonProperty("updateTimeStart")]
    public string? UpdateTimeStart { get; set; }

    [JsonProperty("updateTimeEnd")]
    public string? UpdateTimeEnd { get; set; }

    [JsonProperty("page")]
    public int Page { get; set; } = 1;

    [JsonIgnore]
    public int PageNum
    {
        get => Page;
        set => Page = value;
    }

    [JsonIgnore]
    public int PageNo
    {
        get => Page;
        set => Page = value;
    }

    [JsonProperty("size")]
    public int Size { get; set; } = 20;

    [JsonIgnore]
    public int PageSize
    {
        get => Size;
        set => Size = value;
    }

    [JsonProperty("sortField")]
    public string? SortField { get; set; }

    [JsonProperty("sortOrder")]
    public string? SortOrder { get; set; }

    [JsonProperty("orderField")]
    public string? OrderField { get; set; }

    [JsonProperty("orderDir")]
    public string? OrderDir { get; set; }

    [JsonProperty("advancedQuery")]
    public string? AdvancedQuery { get; set; }

    [JsonProperty("filter")]
    public string? Filter { get; set; }

    [JsonProperty("field")]
    public string? Field { get; set; }

    [JsonProperty("extraQueryField")]
    public string? ExtraQueryField { get; set; }

    [JsonProperty("extraQueryFilterOptions")]
    public string? ExtraQueryFilterOptions { get; set; }

    public IssueSearchFilter Normalize(int defaultPageSize, int maxPageSize)
    {
        Page = Page <= 0 ? 1 : Page;
        Size = Size <= 0 ? defaultPageSize : Math.Min(Size, maxPageSize);
        if (string.IsNullOrWhiteSpace(SortField))
        {
            SortField = OrderField ?? "updateDate";
        }

        if (string.IsNullOrWhiteSpace(SortOrder))
        {
            SortOrder = NormalizeSortOrder(OrderDir) ?? "descend";
        }

        return this;
    }

    private static string? NormalizeSortOrder(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? "descend"
            : value.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? "ascend"
                : value;
    }
}

public class PagedResult<T>
{
    [JsonProperty("totalCount")]
    public int TotalCount { get; set; }

    [JsonProperty("total")]
    public int Total
    {
        get => TotalCount;
        set => TotalCount = value;
    }

    [JsonProperty("pageNo")]
    public int PageNo { get; set; }

    [JsonProperty("pageNum")]
    public int PageNum
    {
        get => PageNo;
        set => PageNo = value;
    }

    [JsonProperty("pageSize")]
    public int PageSize { get; set; }

    [JsonProperty("list")]
    public List<T> List { get; set; } = new();

    [JsonIgnore]
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}

public class ApiResponse<T>
{
    [JsonProperty("code")]
    public int Code { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("data")]
    public T? Data { get; set; }

    [JsonIgnore]
    public bool IsSuccess => Code == 200;
}

public class LoginRequest
{
    [JsonProperty("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonProperty("password")]
    public string Password { get; set; } = string.Empty;

    [JsonProperty("verificationCode")]
    public string? VerificationCode { get; set; }
}

public class LoginResponse
{
    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("userId")]
    public string? UserId { get; set; }

    [JsonProperty("userName")]
    public string? UserName { get; set; }
}

public class EncryptKeyResponse
{
    [JsonProperty("encryptKey")]
    public string? EncryptKey { get; set; }

    [JsonProperty("encryptIv")]
    public string? EncryptIv { get; set; }
}

public class LoggedUserInfoResponse
{
    [JsonProperty("nodeMark")]
    public string? NodeMark { get; set; }

    [JsonProperty("userId")]
    public string? UserId { get; set; }

    [JsonProperty("systemAddress")]
    public string? SystemAddress { get; set; }
}

public class AjaxLoginResponse
{
    [JsonProperty("loginSuccess")]
    public bool LoginSuccess { get; set; }

    [JsonProperty("indexUrl")]
    public string? IndexUrl { get; set; }

    [JsonProperty("messageCode")]
    public int? MessageCode { get; set; }

    [JsonProperty("messageData")]
    public string? MessageData { get; set; }

    [JsonProperty("useKeycloak")]
    public bool UseKeycloak { get; set; }
}

public class ProjectSummary
{
    public string? ProjectId { get; set; }
    public string? ProjectAs { get; set; }
    public string? ProjectName { get; set; }
    public string? SampleIssueId { get; set; }
    public string? SampleIssueNum { get; set; }
    public string? SampleTitle { get; set; }
}

public class AdvancedQueryCondition
{
    [JsonProperty("logic")]
    public string Logic { get; set; } = "And";

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("not")]
    public bool Not { get; set; }

    [JsonProperty("empty")]
    public bool Empty { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}

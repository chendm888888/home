namespace JzDevOpsRequirements.Models;

public class JzDevOpsOptions
{
    public string BaseUrl { get; set; } = "http://jzdevops.szkingdom.com:8080";
    public string LoginEndpoint { get; set; } = "/gateway/core/core/user/security/ajaxLogin";
    public string LoggedUserInfoEndpoint { get; set; } = "/gateway/core/core/user/security/getLoggedUserInfo";
    public string EncryptKeyEndpoint { get; set; } = "/gateway/core/core/system/base/getEncryptKey";
    public string GlobalSearchEndpoint { get; set; } = "/gateway/core/core/global/search/listResult";
    public string SearchIssueEndpoint { get; set; } = "/gateway/issue/issue/issue/searchIssue";
    public string IssueDetailEndpoint { get; set; } = "/gateway/issue/issue/issue/detail";
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Token { get; set; }
    public string? DefaultProjectId { get; set; }
    public int DefaultPageSize { get; set; } = 20;
    public int MaxPageSize { get; set; } = 100;
    public int MaxRecords { get; set; } = 500;
    public int TimeoutSeconds { get; set; } = 30;
    public int DetailConcurrency { get; set; } = 4;
}

public class OutputOptions
{
    public string? OutputDirectory { get; set; }
    public string DefaultFormat { get; set; } = "json";
}

public class StorageApiOptions
{
    public bool Enabled { get; set; }
    public string? BaseUrl { get; set; }
    public string TableName { get; set; } = "jzdevops_requirements";
    public int TimeoutSeconds { get; set; } = 30;
    public string HealthEndpoint { get; set; } = "/health";
    public string DataEndpointBase { get; set; } = "/api/data";
}

public class InteractiveOptions
{
    public string DefaultTimeType { get; set; } = "update";
    public DateTime? DefaultStartTime { get; set; }
    public DateTime? DefaultEndTime { get; set; }
    public int? DefaultMaxRecords { get; set; }
    public bool DefaultIncludeDetails { get; set; } = true;
    public int PollIntervalSeconds { get; set; } = 10;
}

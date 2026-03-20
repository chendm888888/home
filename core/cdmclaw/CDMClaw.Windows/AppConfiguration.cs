using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using CDMClaw.Core.AI;
using CDMClaw.Core.WeWork;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 应用程序配置。
    /// </summary>
    public class Configuration
    {
        public AgentConfiguration AgentConfig { get; set; } = new AgentConfiguration();
        public System.Collections.Generic.List<WeWorkConfig>? WeWorkConfigs { get; set; }
        public string DefaultWeWork { get; set; } = string.Empty;
        public string CurrentUserId { get; set; } = string.Empty;
        public TaskSourceConfiguration StorageApi { get; set; } = new TaskSourceConfiguration();

        [JsonIgnore]
        public TaskSourceConfiguration TaskSource
        {
            get => StorageApi;
            set => StorageApi = value ?? new TaskSourceConfiguration();
        }
    }

    /// <summary>
    /// HTTP 任务源配置。
    /// </summary>
    public class TaskSourceConfiguration
    {
        public bool Enabled { get; set; } = true;
        public string BaseUrl { get; set; } = string.Empty;
        public string TableName { get; set; } = "jzdevops_requirements";
        public string SettingsTableName { get; set; } = "cdmclaw_user_settings";
        public int TimeoutSeconds { get; set; } = 30;
        public string HealthEndpoint { get; set; } = "/health";
        public string DataEndpointBase { get; set; } = "/api/data";
        public int Limit { get; set; } = 20;
        public string OrderBy { get; set; } = "issue_id";
        public bool Descending { get; set; } = true;
        public string IdField { get; set; } = "uuid";
        public string RequirementIdField { get; set; } = "issue_id";
        public string ProductIdField { get; set; } = "product_id";
        public string DeveloperField { get; set; } = "developer";
        public string RequirementStatusField { get; set; } = "requirement_status";
        public string NameField { get; set; } = "title";
        public string DescriptionField { get; set; } = "description";
        public string CreatedTimeField { get; set; } = "synced_at";
        public string AgentName { get; set; } = string.Empty;

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(BaseUrl) &&
                   !string.IsNullOrWhiteSpace(TableName);
        }

        public string GetNormalizedBaseUrl()
        {
            return (BaseUrl ?? string.Empty).Trim().TrimEnd('/');
        }

        public string GetNormalizedDataEndpointBase()
        {
            string endpointBase = string.IsNullOrWhiteSpace(DataEndpointBase) ? "/api/data" : DataEndpointBase.Trim();
            if (!endpointBase.StartsWith("/", StringComparison.Ordinal))
            {
                endpointBase = "/" + endpointBase;
            }

            return endpointBase.TrimEnd('/');
        }
    }

    internal static class ConfigurationStore
    {
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static string GetConfigurationPath()
        {
            string? discoveredPath = FindPreferredConfigurationPath();
            if (!string.IsNullOrWhiteSpace(discoveredPath))
            {
                return discoveredPath;
            }

            return "cdmclaw.json";
        }

        private static string? FindPreferredConfigurationPath()
        {
            string? currentDirectoryCandidate = FindHighestConfigurationPath(Environment.CurrentDirectory);
            if (!string.IsNullOrWhiteSpace(currentDirectoryCandidate))
            {
                return currentDirectoryCandidate;
            }

            string? baseDirectoryCandidate = FindHighestConfigurationPath(AppDomain.CurrentDomain.BaseDirectory);
            if (!string.IsNullOrWhiteSpace(baseDirectoryCandidate))
            {
                return baseDirectoryCandidate;
            }

            return null;
        }

        private static string? FindHighestConfigurationPath(string? startDirectory)
        {
            if (string.IsNullOrWhiteSpace(startDirectory) || !Directory.Exists(startDirectory))
            {
                return null;
            }

            var directory = new DirectoryInfo(startDirectory);
            string? discoveredPath = null;

            while (directory != null)
            {
                string candidatePath = Path.Combine(directory.FullName, "cdmclaw.json");
                if (File.Exists(candidatePath))
                {
                    discoveredPath = candidatePath;
                }

                directory = directory.Parent;
            }

            return discoveredPath;
        }

        public static Configuration? Load()
        {
            string configPath = GetConfigurationPath();
            if (!File.Exists(configPath))
            {
                return null;
            }

            string json = File.ReadAllText(configPath);
            Configuration? config = JsonSerializer.Deserialize<Configuration>(json);
            if (config == null)
            {
                return null;
            }

            config.StorageApi ??= new TaskSourceConfiguration();

            using JsonDocument document = JsonDocument.Parse(json);
            if ((!document.RootElement.TryGetProperty("StorageApi", out _) &&
                 document.RootElement.TryGetProperty("TaskSource", out JsonElement taskSourceElement)) &&
                taskSourceElement.ValueKind == JsonValueKind.Object)
            {
                TaskSourceConfiguration? legacyTaskSource = taskSourceElement.Deserialize<TaskSourceConfiguration>();
                if (legacyTaskSource != null)
                {
                    config.StorageApi = legacyTaskSource;
                }
            }

            return config;
        }

        public static void Save(Configuration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            configuration.StorageApi ??= new TaskSourceConfiguration();

            string configPath = GetConfigurationPath();
            string json = JsonSerializer.Serialize(configuration, SerializerOptions);
            File.WriteAllText(configPath, json);
        }
    }
}

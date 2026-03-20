using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CDMClaw.Core;

namespace CDMClaw.Windows
{
    internal sealed class HttpTaskSourceClient
    {
        private static readonly string[] ResponseCollectionProperties = { "data", "items", "rows", "list" };
        private readonly HttpClient _httpClient;

        public HttpTaskSourceClient(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient();
        }

        public async Task<IReadOnlyList<TaskInfo>> LoadTasksAsync(
            TaskSourceConfiguration config,
            string defaultAgentName,
            CancellationToken cancellationToken = default)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (!config.IsValid())
            {
                throw new InvalidOperationException("HTTP task source configuration is incomplete. Please set BaseUrl and TableName first.");
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, config.TimeoutSeconds)));

            using var request = new HttpRequestMessage(HttpMethod.Get, BuildQueryUri(config));
            using HttpResponseMessage response = await _httpClient.SendAsync(request, timeoutCts.Token);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(timeoutCts.Token);
            using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: timeoutCts.Token);

            var tasks = new List<TaskInfo>();
            foreach (JsonElement row in EnumerateRows(document.RootElement))
            {
                if (row.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                TaskInfo task = MapTask(row, config, defaultAgentName);
                tasks.Add(task);
            }

            return tasks;
        }

        private static string BuildQueryUri(TaskSourceConfiguration config)
        {
            string url =
                $"{config.GetNormalizedBaseUrl()}{config.GetNormalizedDataEndpointBase()}/{Uri.EscapeDataString(config.TableName)}?_limit={Math.Max(1, config.Limit)}";

            if (!string.IsNullOrWhiteSpace(config.OrderBy))
            {
                url += $"&_orderBy={Uri.EscapeDataString(config.OrderBy.Trim())}";
                url += $"&_desc={config.Descending.ToString().ToLowerInvariant()}";
            }

            return url;
        }

        private static IEnumerable<JsonElement> EnumerateRows(JsonElement rootElement)
        {
            if (rootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in rootElement.EnumerateArray())
                {
                    yield return item;
                }

                yield break;
            }

            if (rootElement.ValueKind != JsonValueKind.Object)
            {
                yield break;
            }

            foreach (string propertyName in ResponseCollectionProperties)
            {
                if (TryGetProperty(rootElement, propertyName, out JsonElement collection) &&
                    collection.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement item in collection.EnumerateArray())
                    {
                        yield return item;
                    }

                    yield break;
                }
            }

            yield return rootElement;
        }

        private static TaskInfo MapTask(JsonElement row, TaskSourceConfiguration config, string defaultAgentName)
        {
            string id = GetString(row, config.IdField, "uuid", "id", "issue_id");
            string requirementId = GetString(row, config.RequirementIdField, "issue_id", "requirement_id", "req_id", "id");
            string productId = GetString(row, config.ProductIdField, "product_id", "productId");
            string developerName = GetString(
                row,
                config.DeveloperField,
                "developer",
                "developer_name",
                "assignee",
                "assignee_name",
                "owner",
                "owner_name");
            string requirementStatus = GetString(
                row,
                config.RequirementStatusField,
                "requirement_status",
                "issue_status",
                "status",
                "state",
                "workflow_status");
            string name = GetString(row, config.NameField, "title", "name", "summary", "subject");
            string summaryText = GetString(
                row,
                config.DescriptionField,
                "description",
                "summary",
                "detail",
                "content",
                "title",
                "name");
            string detailText = GetString(
                row,
                "description_text",
                "detail_text",
                "description_detail",
                "detail",
                "content");

            if (string.IsNullOrWhiteSpace(id))
            {
                id = !string.IsNullOrWhiteSpace(requirementId) ? requirementId : Guid.NewGuid().ToString();
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                name = !string.IsNullOrWhiteSpace(requirementId) ? requirementId : id;
            }

            if (string.IsNullOrWhiteSpace(summaryText))
            {
                summaryText = name;
            }

            if (string.IsNullOrWhiteSpace(detailText))
            {
                detailText = summaryText;
            }

            return new TaskInfo
            {
                Id = id,
                RequirementId = requirementId,
                ProductId = productId,
                DeveloperName = developerName,
                RequirementStatus = requirementStatus,
                Name = name,
                Description = detailText,
                SummaryText = summaryText,
                DetailText = detailText,
                Status = TaskAIStatus.Pending,
                CreatedTime = GetDateTime(row, config.CreatedTimeField, "requirement_time", "created_at", "createdTime", "synced_at", "updated_at"),
                AgentName = !string.IsNullOrWhiteSpace(config.AgentName) ? config.AgentName : defaultAgentName
            };
        }

        private static DateTime GetDateTime(JsonElement element, params string[] fieldNames)
        {
            foreach (string fieldName in fieldNames)
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    continue;
                }

                if (!TryGetProperty(element, fieldName, out JsonElement value))
                {
                    continue;
                }

                if (value.ValueKind == JsonValueKind.String)
                {
                    string raw = value.GetString() ?? string.Empty;
                    if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime parsed))
                    {
                        return parsed;
                    }
                }

                if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out long unixValue))
                {
                    try
                    {
                        return DateTimeOffset.FromUnixTimeSeconds(unixValue).LocalDateTime;
                    }
                    catch
                    {
                    }
                }
            }

            return DateTime.Now;
        }

        private static string GetString(JsonElement element, params string[] fieldNames)
        {
            foreach (string fieldName in fieldNames)
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    continue;
                }

                if (!TryGetProperty(element, fieldName, out JsonElement value))
                {
                    continue;
                }

                string? stringValue = value.ValueKind switch
                {
                    JsonValueKind.String => value.GetString(),
                    JsonValueKind.Number => value.GetRawText(),
                    JsonValueKind.True => bool.TrueString,
                    JsonValueKind.False => bool.FalseString,
                    _ => null
                };

                if (!string.IsNullOrWhiteSpace(stringValue))
                {
                    return stringValue.Trim();
                }
            }

            return string.Empty;
        }

        private static bool TryGetProperty(JsonElement element, string propertyName, out JsonElement value)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}

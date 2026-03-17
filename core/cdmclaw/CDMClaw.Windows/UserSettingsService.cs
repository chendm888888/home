using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CDMClaw.Windows
{
    internal sealed class UserSettingsService
    {
        private readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public UserSettingsService(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient();
        }

        public async Task<UserSettingsProfile> LoadAsync(
            Configuration configuration,
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            string normalizedUserId = (userId ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalizedUserId))
            {
                return new UserSettingsProfile();
            }

            List<UserSettingRecord> localRecords = LoadLocalRecords()
                .Where(record => string.Equals(record.UserId, normalizedUserId, StringComparison.OrdinalIgnoreCase))
                .ToList();

            List<UserSettingRecord> mergedRecords = new List<UserSettingRecord>(localRecords);
            if (configuration.StorageApi.Enabled && configuration.StorageApi.IsValid())
            {
                try
                {
                    IReadOnlyList<UserSettingRecord> remoteRecords = await LoadRemoteRecordsAsync(
                        configuration.StorageApi,
                        normalizedUserId,
                        cancellationToken);

                    if (remoteRecords.Count > 0)
                    {
                        mergedRecords = MergeRecords(localRecords, remoteRecords);
                        SaveLocalRecordsForUser(normalizedUserId, mergedRecords);
                    }
                }
                catch when (localRecords.Count > 0)
                {
                    mergedRecords = localRecords;
                }
            }

            return UserSettingsProfile.FromRecords(normalizedUserId, mergedRecords);
        }

        public async Task SaveAsync(
            Configuration configuration,
            UserSettingsProfile settings,
            CancellationToken cancellationToken = default)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            string normalizedUserId = (settings.UserId ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalizedUserId))
            {
                throw new InvalidOperationException("用户ID不能为空。");
            }

            DateTime timestamp = DateTime.Now;
            List<UserSettingRecord> records = settings.NormalizeRecords(timestamp).ToList();
            SaveLocalRecordsForUser(normalizedUserId, records);

            if (configuration.StorageApi.Enabled && configuration.StorageApi.IsValid())
            {
                await UpsertRemoteRecordsAsync(configuration.StorageApi, normalizedUserId, records, cancellationToken);
            }
        }

        private string GetLocalSettingsPath()
        {
            string baseDirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cdmclaw.user-settings.json");
            if (Directory.Exists(AppDomain.CurrentDomain.BaseDirectory))
            {
                return baseDirectoryPath;
            }

            return "cdmclaw.user-settings.json";
        }

        private List<UserSettingRecord> LoadLocalRecords()
        {
            string path = GetLocalSettingsPath();
            if (!File.Exists(path))
            {
                return new List<UserSettingRecord>();
            }

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<UserSettingRecord>();
            }

            UserSettingsFileModel? model = JsonSerializer.Deserialize<UserSettingsFileModel>(json);
            return model?.Records ?? new List<UserSettingRecord>();
        }

        private void SaveLocalRecordsForUser(string userId, IReadOnlyList<UserSettingRecord> records)
        {
            List<UserSettingRecord> allRecords = LoadLocalRecords()
                .Where(record => !string.Equals(record.UserId, userId, StringComparison.OrdinalIgnoreCase))
                .ToList();

            allRecords.AddRange(records);

            string path = GetLocalSettingsPath();
            string json = JsonSerializer.Serialize(new UserSettingsFileModel { Records = allRecords }, SerializerOptions);
            File.WriteAllText(path, json);
        }

        private async Task<IReadOnlyList<UserSettingRecord>> LoadRemoteRecordsAsync(
            TaskSourceConfiguration storageApi,
            string userId,
            CancellationToken cancellationToken)
        {
            string requestUrl =
                $"{storageApi.GetNormalizedBaseUrl()}{storageApi.GetNormalizedDataEndpointBase()}/{Uri.EscapeDataString(storageApi.SettingsTableName)}" +
                $"?user_id={Uri.EscapeDataString(userId)}&_limit=100";

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, storageApi.TimeoutSeconds)));

            using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            using HttpResponseMessage response = await _httpClient.SendAsync(request, timeoutCts.Token);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(timeoutCts.Token);
            using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: timeoutCts.Token);

            var records = new List<UserSettingRecord>();
            foreach (JsonElement element in EnumerateRows(document.RootElement))
            {
                if (element.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                string settingType = GetString(element, "setting_type");
                if (string.IsNullOrWhiteSpace(settingType))
                {
                    continue;
                }

                records.Add(new UserSettingRecord
                {
                    Id = GetString(element, "id"),
                    UserId = GetString(element, "user_id"),
                    SettingType = settingType,
                    SettingValue = GetString(element, "setting_value"),
                    SettingDateTime = GetDateTime(element, "setting_datetime")
                });
            }

            return records;
        }

        private async Task UpsertRemoteRecordsAsync(
            TaskSourceConfiguration storageApi,
            string userId,
            IReadOnlyList<UserSettingRecord> records,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<UserSettingRecord> existingRecords;
            try
            {
                existingRecords = await LoadRemoteRecordsAsync(storageApi, userId, cancellationToken);
            }
            catch
            {
                existingRecords = Array.Empty<UserSettingRecord>();
            }

            var existingById = existingRecords
                .Where(record => !string.IsNullOrWhiteSpace(record.Id))
                .ToDictionary(record => record.Id, StringComparer.OrdinalIgnoreCase);
            var existingBySignature = existingRecords
                .GroupBy(BuildSignature, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => new Queue<UserSettingRecord>(group),
                    StringComparer.OrdinalIgnoreCase);
            var currentIds = new HashSet<string>(
                records.Where(record => !string.IsNullOrWhiteSpace(record.Id)).Select(record => record.Id),
                StringComparer.OrdinalIgnoreCase);

            foreach (var record in records)
            {
                if (!string.IsNullOrWhiteSpace(record.Id) && existingById.ContainsKey(record.Id))
                {
                    await SendUpdateAsync(storageApi, record, cancellationToken);
                }
                else if (existingBySignature.TryGetValue(BuildSignature(record), out Queue<UserSettingRecord>? matches) &&
                         matches.Count > 0)
                {
                    record.Id = matches.Dequeue().Id;
                    currentIds.Add(record.Id);
                    await SendUpdateAsync(storageApi, record, cancellationToken);
                }
                else
                {
                    await SendInsertAsync(storageApi, record, cancellationToken);
                }
            }

            foreach (var removedRecord in existingRecords)
            {
                if (!string.IsNullOrWhiteSpace(removedRecord.Id) && !currentIds.Contains(removedRecord.Id))
                {
                    await SendDeleteAsync(storageApi, removedRecord.Id, cancellationToken);
                }
            }
        }

        private async Task SendInsertAsync(TaskSourceConfiguration storageApi, UserSettingRecord record, CancellationToken cancellationToken)
        {
            var payload = new
            {
                data = new Dictionary<string, object?>
                {
                    ["id"] = record.Id,
                    ["user_id"] = record.UserId,
                    ["setting_type"] = record.SettingType,
                    ["setting_value"] = record.SettingValue,
                    ["setting_datetime"] = record.SettingDateTime.ToString("yyyy-MM-dd HH:mm:ss")
                }
            };

            await SendJsonAsync(HttpMethod.Post, storageApi, payload, cancellationToken);
        }

        private async Task SendUpdateAsync(TaskSourceConfiguration storageApi, UserSettingRecord record, CancellationToken cancellationToken)
        {
            var payload = new
            {
                data = new Dictionary<string, object?>
                {
                    ["setting_value"] = record.SettingValue,
                    ["setting_datetime"] = record.SettingDateTime.ToString("yyyy-MM-dd HH:mm:ss")
                },
                where = new Dictionary<string, object?>
                {
                    ["id"] = record.Id
                }
            };

            await SendJsonAsync(HttpMethod.Put, storageApi, payload, cancellationToken);
        }

        private async Task SendDeleteAsync(TaskSourceConfiguration storageApi, string recordId, CancellationToken cancellationToken)
        {
            var payload = new
            {
                where = new Dictionary<string, object?>
                {
                    ["id"] = recordId
                }
            };

            await SendJsonAsync(HttpMethod.Delete, storageApi, payload, cancellationToken);
        }

        private async Task SendJsonAsync(
            HttpMethod method,
            TaskSourceConfiguration storageApi,
            object payload,
            CancellationToken cancellationToken)
        {
            string requestUrl =
                $"{storageApi.GetNormalizedBaseUrl()}{storageApi.GetNormalizedDataEndpointBase()}/{Uri.EscapeDataString(storageApi.SettingsTableName)}";

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, storageApi.TimeoutSeconds)));

            string json = JsonSerializer.Serialize(payload);
            using var request = new HttpRequestMessage(method, requestUrl)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            using HttpResponseMessage response = await _httpClient.SendAsync(request, timeoutCts.Token);
            response.EnsureSuccessStatusCode();
        }

        private static List<UserSettingRecord> MergeRecords(
            IReadOnlyList<UserSettingRecord> localRecords,
            IReadOnlyList<UserSettingRecord> remoteRecords)
        {
            var merged = new Dictionary<string, UserSettingRecord>(StringComparer.OrdinalIgnoreCase);

            foreach (var localRecord in localRecords)
            {
                merged[BuildIdentity(localRecord)] = localRecord.Clone();
            }

            foreach (var remoteRecord in remoteRecords)
            {
                merged[BuildIdentity(remoteRecord)] = remoteRecord.Clone();
            }

            return merged.Values.ToList();
        }

        private static string BuildIdentity(UserSettingRecord record)
        {
            if (!string.IsNullOrWhiteSpace(record.Id))
            {
                return $"id:{record.Id.Trim()}";
            }

            return $"sig:{BuildSignature(record)}";
        }

        private static string BuildSignature(UserSettingRecord record)
        {
            string settingType = (record.SettingType ?? string.Empty).Trim();
            string settingValue = (record.SettingValue ?? string.Empty).Trim();
            string settingDateTime = record.SettingDateTime == default
                ? string.Empty
                : record.SettingDateTime.ToString("yyyy-MM-dd HH:mm:ss");

            return $"{settingType}\n{settingValue}\n{settingDateTime}";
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

            if (rootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (string propertyName in new[] { "data", "items", "rows", "list" })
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
            }
        }

        private static string GetString(JsonElement element, string propertyName)
        {
            if (!TryGetProperty(element, propertyName, out JsonElement value))
            {
                return string.Empty;
            }

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString() ?? string.Empty,
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.True => bool.TrueString,
                JsonValueKind.False => bool.FalseString,
                _ => string.Empty
            };
        }

        private static DateTime GetDateTime(JsonElement element, string propertyName)
        {
            if (!TryGetProperty(element, propertyName, out JsonElement value))
            {
                return DateTime.Now;
            }

            if (value.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(value.GetString(), out DateTime parsed))
            {
                return parsed;
            }

            return DateTime.Now;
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

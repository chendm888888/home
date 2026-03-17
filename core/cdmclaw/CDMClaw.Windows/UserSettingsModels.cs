using System;
using System.Collections.Generic;
using System.Linq;

namespace CDMClaw.Windows
{
    internal sealed class UserSettingRecord
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string SettingType { get; set; } = string.Empty;
        public string SettingValue { get; set; } = string.Empty;
        public DateTime SettingDateTime { get; set; } = DateTime.Now;

        public UserSettingRecord Clone()
        {
            return new UserSettingRecord
            {
                Id = Id,
                UserId = UserId,
                SettingType = SettingType,
                SettingValue = SettingValue,
                SettingDateTime = SettingDateTime
            };
        }
    }

    internal sealed class UserSettingsFileModel
    {
        public List<UserSettingRecord> Records { get; set; } = new List<UserSettingRecord>();
    }

    internal sealed class UserSettingsProfile
    {
        public string UserId { get; set; } = string.Empty;
        public List<UserSettingRecord> Records { get; set; } = new List<UserSettingRecord>();

        public bool HasUserId()
        {
            return !string.IsNullOrWhiteSpace(UserId);
        }

        public UserSettingsProfile Clone()
        {
            return new UserSettingsProfile
            {
                UserId = UserId,
                Records = Records.Select(record => record.Clone()).ToList()
            };
        }

        public IReadOnlyList<UserSettingRecord> NormalizeRecords(DateTime timestamp)
        {
            string normalizedUserId = (UserId ?? string.Empty).Trim();
            var normalizedRecords = new List<UserSettingRecord>();

            foreach (var sourceRecord in Records)
            {
                string settingType = (sourceRecord.SettingType ?? string.Empty).Trim();
                string settingValue = (sourceRecord.SettingValue ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(settingType) && string.IsNullOrWhiteSpace(settingValue))
                {
                    continue;
                }

                DateTime settingDateTime = sourceRecord.SettingDateTime == default ? timestamp : sourceRecord.SettingDateTime;
                normalizedRecords.Add(new UserSettingRecord
                {
                    Id = string.IsNullOrWhiteSpace(sourceRecord.Id) ? Guid.NewGuid().ToString("N") : sourceRecord.Id.Trim(),
                    UserId = normalizedUserId,
                    SettingType = settingType,
                    SettingValue = settingValue,
                    SettingDateTime = settingDateTime
                });
            }

            return normalizedRecords;
        }

        public static UserSettingsProfile FromRecords(string userId, IEnumerable<UserSettingRecord> records)
        {
            return new UserSettingsProfile
            {
                UserId = userId,
                Records = records
                    .Select(record => record.Clone())
                    .OrderBy(record => record.SettingType, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(record => record.SettingDateTime)
                    .ToList()
            };
        }
    }
}

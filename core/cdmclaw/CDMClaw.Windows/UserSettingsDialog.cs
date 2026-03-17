using System;
using System.Drawing;
using System.Windows.Forms;

namespace CDMClaw.Windows
{
    internal sealed class UserSettingsDialog : Form
    {
        private readonly TextBox _userIdTextBox;
        private readonly DataGridView _settingsGridView;

        public UserSettingsProfile Settings { get; private set; }

        public UserSettingsDialog(UserSettingsProfile settings)
        {
            Settings = settings?.Clone() ?? new UserSettingsProfile();

            Text = "用户设置";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(920, 520);

            var rootPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            rootPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Controls.Add(rootPanel);

            var userPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2
            };
            userPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            userPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rootPanel.Controls.Add(userPanel, 0, 0);

            var userIdLabel = new Label
            {
                Text = "用户ID",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _userIdTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = Settings.UserId
            };
            userPanel.Controls.Add(userIdLabel, 0, 0);
            userPanel.Controls.Add(_userIdTextBox, 1, 0);

            var tipLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = "每一行是一条设置记录，包含设置类型、设置值、设置时间。",
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleLeft
            };
            rootPanel.Controls.Add(tipLabel, 0, 1);

            _settingsGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var idColumn = new DataGridViewTextBoxColumn
            {
                Name = "idColumn",
                HeaderText = "ID",
                Visible = false
            };
            var typeColumn = new DataGridViewTextBoxColumn
            {
                Name = "typeColumn",
                HeaderText = "设置类型",
                FillWeight = 28
            };
            var valueColumn = new DataGridViewTextBoxColumn
            {
                Name = "valueColumn",
                HeaderText = "设置值",
                FillWeight = 48,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            };
            var timeColumn = new DataGridViewTextBoxColumn
            {
                Name = "timeColumn",
                HeaderText = "设置时间",
                FillWeight = 24
            };

            _settingsGridView.Columns.AddRange(idColumn, typeColumn, valueColumn, timeColumn);
            _settingsGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            rootPanel.Controls.Add(_settingsGridView, 0, 2);

            var bottomPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2
            };
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            rootPanel.Controls.Add(bottomPanel, 0, 3);

            var actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };
            var addRowButton = new Button
            {
                Text = "新增一行",
                Width = 100
            };
            addRowButton.Click += AddRowButton_Click;
            var removeRowButton = new Button
            {
                Text = "删除选中行",
                Width = 100
            };
            removeRowButton.Click += RemoveRowButton_Click;
            actionPanel.Controls.Add(addRowButton);
            actionPanel.Controls.Add(removeRowButton);
            bottomPanel.Controls.Add(actionPanel, 0, 0);

            var confirmPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            var okButton = new Button
            {
                Text = "确定",
                DialogResult = DialogResult.OK,
                Width = 90
            };
            okButton.Click += OkButton_Click;
            var cancelButton = new Button
            {
                Text = "取消",
                DialogResult = DialogResult.Cancel,
                Width = 90
            };
            confirmPanel.Controls.Add(okButton);
            confirmPanel.Controls.Add(cancelButton);
            bottomPanel.Controls.Add(confirmPanel, 1, 0);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            LoadRows();
        }

        private void LoadRows()
        {
            _settingsGridView.Rows.Clear();

            foreach (var record in Settings.Records)
            {
                _settingsGridView.Rows.Add(
                    record.Id,
                    record.SettingType,
                    record.SettingValue,
                    record.SettingDateTime == default ? string.Empty : record.SettingDateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            }
        }

        private void AddRowButton_Click(object? sender, EventArgs e)
        {
            _settingsGridView.Rows.Add(string.Empty, string.Empty, string.Empty, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        private void RemoveRowButton_Click(object? sender, EventArgs e)
        {
            if (_settingsGridView.SelectedRows.Count == 0)
            {
                return;
            }

            foreach (DataGridViewRow row in _settingsGridView.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    _settingsGridView.Rows.Remove(row);
                }
            }
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            string userId = _userIdTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("请输入用户ID。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            var profile = new UserSettingsProfile
            {
                UserId = userId
            };

            foreach (DataGridViewRow row in _settingsGridView.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string settingType = row.Cells["typeColumn"].Value?.ToString()?.Trim() ?? string.Empty;
                string settingValue = row.Cells["valueColumn"].Value?.ToString()?.Trim() ?? string.Empty;
                string settingTimeText = row.Cells["timeColumn"].Value?.ToString()?.Trim() ?? string.Empty;
                string recordId = row.Cells["idColumn"].Value?.ToString()?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(settingType) && string.IsNullOrWhiteSpace(settingValue))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(settingType))
                {
                    MessageBox.Show("存在未填写设置类型的记录，请检查。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                DateTime settingDateTime;
                if (string.IsNullOrWhiteSpace(settingTimeText))
                {
                    settingDateTime = DateTime.Now;
                }
                else if (!DateTime.TryParse(settingTimeText, out settingDateTime))
                {
                    MessageBox.Show($"设置时间格式无效: {settingTimeText}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                profile.Records.Add(new UserSettingRecord
                {
                    Id = recordId,
                    UserId = userId,
                    SettingType = settingType,
                    SettingValue = settingValue,
                    SettingDateTime = settingDateTime
                });
            }

            Settings = profile;
        }
    }
}

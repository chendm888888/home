using System;
using System.Drawing;
using System.Windows.Forms;

namespace CDMClaw.Windows
{
    /// <summary>
    /// HTTP 任务源配置对话框。
    /// </summary>
    public sealed class TaskSourceSettingsDialog : Form
    {
        private readonly CheckBox _enabledCheckBox;
        private readonly TextBox _baseUrlTextBox;
        private readonly TextBox _tableNameTextBox;
        private readonly NumericUpDown _timeoutNumericUpDown;
        private readonly NumericUpDown _limitNumericUpDown;
        private readonly TextBox _orderByTextBox;
        private readonly CheckBox _descendingCheckBox;
        private readonly TextBox _agentNameTextBox;
        private readonly TextBox _idFieldTextBox;
        private readonly TextBox _requirementIdFieldTextBox;
        private readonly TextBox _productIdFieldTextBox;
        private readonly TextBox _developerFieldTextBox;
        private readonly TextBox _requirementStatusFieldTextBox;
        private readonly TextBox _nameFieldTextBox;
        private readonly TextBox _descriptionFieldTextBox;
        private readonly TextBox _createdTimeFieldTextBox;

        public TaskSourceConfiguration TaskSource { get; private set; }

        public TaskSourceSettingsDialog(TaskSourceConfiguration? configuration)
        {
            TaskSource = Clone(configuration ?? new TaskSourceConfiguration());

            Text = "Task Source Settings";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(720, 600);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 17,
                Padding = new Padding(12),
                AutoSize = false
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Controls.Add(layout);

            _enabledCheckBox = new CheckBox { Text = "Enable HTTP task source", AutoSize = true };
            _baseUrlTextBox = new TextBox();
            _tableNameTextBox = new TextBox();
            _timeoutNumericUpDown = new NumericUpDown { Minimum = 1, Maximum = 300, Value = 30 };
            _limitNumericUpDown = new NumericUpDown { Minimum = 1, Maximum = 500, Value = 20 };
            _orderByTextBox = new TextBox();
            _descendingCheckBox = new CheckBox { Text = "Descending", AutoSize = true };
            _agentNameTextBox = new TextBox();
            _idFieldTextBox = new TextBox();
            _requirementIdFieldTextBox = new TextBox();
            _productIdFieldTextBox = new TextBox();
            _developerFieldTextBox = new TextBox();
            _requirementStatusFieldTextBox = new TextBox();
            _nameFieldTextBox = new TextBox();
            _descriptionFieldTextBox = new TextBox();
            _createdTimeFieldTextBox = new TextBox();

            AddRow(layout, 0, "Enabled", _enabledCheckBox);
            AddRow(layout, 1, "Base URL", _baseUrlTextBox);
            AddRow(layout, 2, "Table", _tableNameTextBox);
            AddRow(layout, 3, "Timeout Seconds", _timeoutNumericUpDown);
            AddRow(layout, 4, "Limit", _limitNumericUpDown);
            AddRow(layout, 5, "Order By", _orderByTextBox);
            AddRow(layout, 6, "Sort", _descendingCheckBox);
            AddRow(layout, 7, "Default Agent", _agentNameTextBox);
            AddRow(layout, 8, "ID Field", _idFieldTextBox);
            AddRow(layout, 9, "Requirement Field", _requirementIdFieldTextBox);
            AddRow(layout, 10, "Product Field", _productIdFieldTextBox);
            AddRow(layout, 11, "Developer Field", _developerFieldTextBox);
            AddRow(layout, 12, "Requirement Status Field", _requirementStatusFieldTextBox);
            AddRow(layout, 13, "Name Field", _nameFieldTextBox);
            AddRow(layout, 14, "Description Field", _descriptionFieldTextBox);
            AddRow(layout, 15, "Time Field", _createdTimeFieldTextBox);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true
            };

            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Width = 90
            };
            okButton.Click += OkButton_Click;

            var cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Width = 90
            };

            buttonPanel.Controls.Add(okButton);
            buttonPanel.Controls.Add(cancelButton);
            AddRow(layout, 16, string.Empty, buttonPanel);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            LoadConfiguration(TaskSource);
        }

        private static void AddRow(TableLayoutPanel layout, int rowIndex, string labelText, Control control)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowIndex == 16 ? 50 : 34));

            var label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true
            };

            control.Dock = DockStyle.Fill;

            layout.Controls.Add(label, 0, rowIndex);
            layout.Controls.Add(control, 1, rowIndex);
        }

        private void LoadConfiguration(TaskSourceConfiguration configuration)
        {
            _enabledCheckBox.Checked = configuration.Enabled;
            _baseUrlTextBox.Text = configuration.BaseUrl;
            _tableNameTextBox.Text = configuration.TableName;
            decimal timeout = configuration.TimeoutSeconds;
            if (timeout < _timeoutNumericUpDown.Minimum)
            {
                timeout = _timeoutNumericUpDown.Minimum;
            }
            if (timeout > _timeoutNumericUpDown.Maximum)
            {
                timeout = _timeoutNumericUpDown.Maximum;
            }

            _timeoutNumericUpDown.Value = timeout;
            decimal limit = configuration.Limit;
            if (limit < _limitNumericUpDown.Minimum)
            {
                limit = _limitNumericUpDown.Minimum;
            }
            if (limit > _limitNumericUpDown.Maximum)
            {
                limit = _limitNumericUpDown.Maximum;
            }

            _limitNumericUpDown.Value = limit;
            _orderByTextBox.Text = configuration.OrderBy;
            _descendingCheckBox.Checked = configuration.Descending;
            _agentNameTextBox.Text = configuration.AgentName;
            _idFieldTextBox.Text = configuration.IdField;
            _requirementIdFieldTextBox.Text = configuration.RequirementIdField;
            _productIdFieldTextBox.Text = configuration.ProductIdField;
            _developerFieldTextBox.Text = configuration.DeveloperField;
            _requirementStatusFieldTextBox.Text = configuration.RequirementStatusField;
            _nameFieldTextBox.Text = configuration.NameField;
            _descriptionFieldTextBox.Text = configuration.DescriptionField;
            _createdTimeFieldTextBox.Text = configuration.CreatedTimeField;
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            var configuration = new TaskSourceConfiguration
            {
                Enabled = _enabledCheckBox.Checked,
                BaseUrl = _baseUrlTextBox.Text.Trim(),
                TableName = _tableNameTextBox.Text.Trim(),
                TimeoutSeconds = (int)_timeoutNumericUpDown.Value,
                Limit = (int)_limitNumericUpDown.Value,
                OrderBy = _orderByTextBox.Text.Trim(),
                Descending = _descendingCheckBox.Checked,
                AgentName = _agentNameTextBox.Text.Trim(),
                IdField = _idFieldTextBox.Text.Trim(),
                RequirementIdField = _requirementIdFieldTextBox.Text.Trim(),
                ProductIdField = _productIdFieldTextBox.Text.Trim(),
                DeveloperField = _developerFieldTextBox.Text.Trim(),
                RequirementStatusField = _requirementStatusFieldTextBox.Text.Trim(),
                NameField = _nameFieldTextBox.Text.Trim(),
                DescriptionField = _descriptionFieldTextBox.Text.Trim(),
                CreatedTimeField = _createdTimeFieldTextBox.Text.Trim(),
                HealthEndpoint = TaskSource.HealthEndpoint,
                DataEndpointBase = TaskSource.DataEndpointBase,
                SettingsTableName = TaskSource.SettingsTableName
            };

            if (configuration.Enabled && !configuration.IsValid())
            {
                MessageBox.Show("Base URL and Table are required when the task source is enabled.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            TaskSource = configuration;
        }

        private static TaskSourceConfiguration Clone(TaskSourceConfiguration configuration)
        {
            return new TaskSourceConfiguration
            {
                Enabled = configuration.Enabled,
                BaseUrl = configuration.BaseUrl,
                TableName = configuration.TableName,
                TimeoutSeconds = configuration.TimeoutSeconds,
                Limit = configuration.Limit,
                OrderBy = configuration.OrderBy,
                Descending = configuration.Descending,
                HealthEndpoint = configuration.HealthEndpoint,
                DataEndpointBase = configuration.DataEndpointBase,
                SettingsTableName = configuration.SettingsTableName,
                AgentName = configuration.AgentName,
                IdField = configuration.IdField,
                RequirementIdField = configuration.RequirementIdField,
                ProductIdField = configuration.ProductIdField,
                DeveloperField = configuration.DeveloperField,
                RequirementStatusField = configuration.RequirementStatusField,
                NameField = configuration.NameField,
                DescriptionField = configuration.DescriptionField,
                CreatedTimeField = configuration.CreatedTimeField
            };
        }
    }
}

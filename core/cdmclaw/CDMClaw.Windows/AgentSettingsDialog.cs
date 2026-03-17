using System;
using System.Linq;
using System.Windows.Forms;
using CDMClaw.Core.AI;

namespace CDMClaw.Windows
{
    /// <summary>
    /// AI Agent 设置对话框。
    /// </summary>
    public partial class AgentSettingsDialog : Form
    {
        private readonly AgentConfiguration _agentConfig;
        private AgentConfig? _currentAgent;

        public bool ConfigurationChanged { get; private set; }

        public AgentSettingsDialog(AgentConfiguration? config)
        {
            InitializeComponent();
            _agentConfig = CloneAgentConfiguration(config);
        }

        private void AgentSettingsDialog_Load(object? sender, EventArgs e)
        {
            LoadAgents();
        }

        private void LoadAgents(string? selectedAgentName = null)
        {
            agentListView.BeginUpdate();
            agentListView.Items.Clear();

            foreach (AgentConfig agent in _agentConfig.Agents)
            {
                var item = new ListViewItem(agent.Name);
                item.SubItems.Add(agent.Type);
                item.SubItems.Add(agent.Enabled ? "启用" : "禁用");
                item.Tag = agent;
                agentListView.Items.Add(item);
            }

            agentListView.EndUpdate();

            if (agentListView.Items.Count == 0)
            {
                _currentAgent = null;
                ClearAgentDetails();
                return;
            }

            string targetName = string.IsNullOrWhiteSpace(selectedAgentName)
                ? _currentAgent?.Name ?? string.Empty
                : selectedAgentName.Trim();

            ListViewItem targetItem = agentListView.Items
                .Cast<ListViewItem>()
                .FirstOrDefault(item => string.Equals(item.Text, targetName, StringComparison.OrdinalIgnoreCase))
                ?? agentListView.Items[0];

            targetItem.Selected = true;
            targetItem.Focused = true;
            targetItem.EnsureVisible();
        }

        private void AgentListView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (agentListView.SelectedItems.Count == 0)
            {
                return;
            }

            _currentAgent = agentListView.SelectedItems[0].Tag as AgentConfig;
            DisplayAgentDetails(_currentAgent);
        }

        private void DisplayAgentDetails(AgentConfig? agent)
        {
            if (agent == null)
            {
                ClearAgentDetails();
                return;
            }

            txtAgentName.Text = agent.Name;
            SelectAgentType(agent.Type);
            txtApiKey.Text = agent.ApiKey;
            txtApiEndpoint.Text = agent.ApiEndpoint;
            txtModel.Text = agent.Model;
            numMaxTokens.Value = Clamp(numMaxTokens, agent.MaxTokens);
            numTemperature.Value = Clamp(numTemperature, (decimal)agent.Temperature);
            chkEnabled.Checked = agent.Enabled;
            numPriority.Value = Clamp(numPriority, agent.Priority);
        }

        private void ClearAgentDetails()
        {
            txtAgentName.Clear();
            cmbAgentType.SelectedIndex = cmbAgentType.Items.Count > 0 ? 0 : -1;
            txtApiKey.Clear();
            txtApiEndpoint.Clear();
            txtModel.Clear();
            numMaxTokens.Value = Clamp(numMaxTokens, 4096);
            numTemperature.Value = Clamp(numTemperature, 0.7m);
            chkEnabled.Checked = true;
            numPriority.Value = Clamp(numPriority, 100);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var newAgent = new AgentConfig
            {
                Name = GenerateNewAgentName(),
                Type = cmbAgentType.Items.Count > 0 ? cmbAgentType.Items[0]?.ToString() ?? "Claude" : "Claude",
                Enabled = true,
                MaxTokens = 4096,
                Temperature = 0.7,
                Priority = 100
            };

            _agentConfig.Agents.Add(newAgent);
            _currentAgent = newAgent;
            LoadAgents(newAgent.Name);
            txtAgentName.Focus();
            txtAgentName.SelectAll();
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (_currentAgent == null)
            {
                MessageBox.Show("请先选择一个 Agent。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtAgentName.Focus();
            txtAgentName.SelectAll();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_currentAgent == null)
            {
                MessageBox.Show("请先选择一个 Agent。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string agentName = _currentAgent.Name;
            DialogResult result = MessageBox.Show(
                $"确定要删除 Agent \"{agentName}\" 吗？",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            _agentConfig.Agents.Remove(_currentAgent);
            if (string.Equals(_agentConfig.DefaultAgent, agentName, StringComparison.OrdinalIgnoreCase))
            {
                NormalizeDefaultAgent();
            }

            SaveConfiguration();
            ConfigurationChanged = true;
            _currentAgent = null;
            LoadAgents();

            MessageBox.Show("删除成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!TrySaveCurrentAgent(out string savedAgentName))
            {
                return;
            }

            SaveConfiguration();
            ConfigurationChanged = true;
            LoadAgents(savedAgentName);
            MessageBox.Show("保存成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool TrySaveCurrentAgent(out string savedAgentName)
        {
            savedAgentName = string.Empty;

            if (_currentAgent == null)
            {
                MessageBox.Show("请先新增或选择一个 Agent。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            string originalName = _currentAgent.Name;
            if (!TryReadAgentFromEditor(_currentAgent, validateDuplicateName: true, out AgentConfig updatedAgent))
            {
                return false;
            }

            _currentAgent.Name = updatedAgent.Name;
            _currentAgent.Type = updatedAgent.Type;
            _currentAgent.ApiKey = updatedAgent.ApiKey;
            _currentAgent.ApiEndpoint = updatedAgent.ApiEndpoint;
            _currentAgent.Model = updatedAgent.Model;
            _currentAgent.MaxTokens = updatedAgent.MaxTokens;
            _currentAgent.Temperature = updatedAgent.Temperature;
            _currentAgent.Enabled = updatedAgent.Enabled;
            _currentAgent.Priority = updatedAgent.Priority;

            if (!_agentConfig.Agents.Contains(_currentAgent))
            {
                _agentConfig.Agents.Add(_currentAgent);
            }

            if (string.Equals(_agentConfig.DefaultAgent, originalName, StringComparison.OrdinalIgnoreCase))
            {
                _agentConfig.DefaultAgent = _currentAgent.Name;
            }

            NormalizeDefaultAgent(_currentAgent.Name);
            savedAgentName = _currentAgent.Name;
            return true;
        }

        private void SaveConfiguration()
        {
            var config = ConfigurationStore.Load() ?? new Configuration();
            config.AgentConfig = CloneAgentConfiguration(_agentConfig);
            ConfigurationStore.Save(config);
        }

        private async void btnTestConnection_Click(object? sender, EventArgs e)
        {
            if (!TryReadAgentFromEditor(_currentAgent, validateDuplicateName: false, out AgentConfig testAgentConfig))
            {
                return;
            }

            try
            {
                btnTestConnection.Enabled = false;
                btnTestConnection.Text = "测试中...";

                IAIAgent? testAgent = testAgentConfig.Type.ToLowerInvariant() switch
                {
                    "claude" => new ClaudeAgent(testAgentConfig),
                    "openai" => new OpenAIAgent(testAgentConfig),
                    "local" => new LocalAgent(testAgentConfig),
                    "codebuddycli" => new CodebuddyCliAgent(testAgentConfig),
                    "codebuddy-cli" => new CodebuddyCliAgent(testAgentConfig),
                    "codebuddy" => new CodebuddyCliAgent(testAgentConfig),
                    "qodercli" => new QoderCliAgent(testAgentConfig),
                    "qoder-cli" => new QoderCliAgent(testAgentConfig),
                    "qoder" => new QoderCliAgent(testAgentConfig),
                    _ => null
                };

                if (testAgent == null)
                {
                    MessageBox.Show("不支持的 Agent 类型。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool connected = await testAgent.TestConnectionAsync();
                if (connected)
                {
                    MessageBox.Show($"Agent \"{testAgentConfig.Name}\" 连接成功。", "连接测试", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Agent \"{testAgentConfig.Name}\" 连接失败，请检查配置。", "连接测试", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接测试失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTestConnection.Enabled = true;
                btnTestConnection.Text = "测试连接";
            }
        }

        private bool TryReadAgentFromEditor(AgentConfig? currentAgent, bool validateDuplicateName, out AgentConfig agent)
        {
            agent = new AgentConfig();

            string agentName = txtAgentName.Text.Trim();
            if (string.IsNullOrWhiteSpace(agentName))
            {
                MessageBox.Show("Agent 名称不能为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAgentName.Focus();
                return false;
            }

            string agentType = cmbAgentType.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(agentType))
            {
                MessageBox.Show("请选择 Agent 类型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAgentType.Focus();
                return false;
            }

            if (validateDuplicateName)
            {
                bool duplicated = _agentConfig.Agents.Any(existingAgent =>
                    !ReferenceEquals(existingAgent, currentAgent) &&
                    string.Equals(existingAgent.Name, agentName, StringComparison.OrdinalIgnoreCase));

                if (duplicated)
                {
                    MessageBox.Show($"Agent 名称重复：{agentName}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAgentName.Focus();
                    txtAgentName.SelectAll();
                    return false;
                }
            }

            agent = new AgentConfig
            {
                Name = agentName,
                Type = agentType,
                ApiKey = txtApiKey.Text.Trim(),
                ApiEndpoint = txtApiEndpoint.Text.Trim(),
                Model = txtModel.Text.Trim(),
                MaxTokens = (int)numMaxTokens.Value,
                Temperature = (double)numTemperature.Value,
                Enabled = chkEnabled.Checked,
                Priority = (int)numPriority.Value
            };

            return true;
        }

        private void NormalizeDefaultAgent(string? preferredAgentName = null)
        {
            if (_agentConfig.Agents.Count == 0)
            {
                _agentConfig.DefaultAgent = string.Empty;
                return;
            }

            bool defaultExists = _agentConfig.Agents.Any(agent =>
                string.Equals(agent.Name, _agentConfig.DefaultAgent, StringComparison.OrdinalIgnoreCase));

            if (defaultExists)
            {
                return;
            }

            AgentConfig? preferredAgent = null;
            if (!string.IsNullOrWhiteSpace(preferredAgentName))
            {
                preferredAgent = _agentConfig.Agents.FirstOrDefault(agent =>
                    string.Equals(agent.Name, preferredAgentName, StringComparison.OrdinalIgnoreCase));
            }

            AgentConfig selectedAgent = preferredAgent
                ?? _agentConfig.Agents.FirstOrDefault(agent => agent.Enabled)
                ?? _agentConfig.Agents[0];

            _agentConfig.DefaultAgent = selectedAgent.Name;
        }

        private void SelectAgentType(string agentType)
        {
            if (string.IsNullOrWhiteSpace(agentType))
            {
                cmbAgentType.SelectedIndex = cmbAgentType.Items.Count > 0 ? 0 : -1;
                return;
            }

            int index = cmbAgentType.FindStringExact(agentType);
            cmbAgentType.SelectedIndex = index >= 0 ? index : (cmbAgentType.Items.Count > 0 ? 0 : -1);
        }

        private string GenerateNewAgentName()
        {
            const string baseName = "New Agent";
            if (_agentConfig.Agents.All(agent => !string.Equals(agent.Name, baseName, StringComparison.OrdinalIgnoreCase)))
            {
                return baseName;
            }

            for (int i = 2; i < 1000; i++)
            {
                string name = $"{baseName} {i}";
                if (_agentConfig.Agents.All(agent => !string.Equals(agent.Name, name, StringComparison.OrdinalIgnoreCase)))
                {
                    return name;
                }
            }

            return $"New Agent {Guid.NewGuid():N}";
        }

        private static decimal Clamp(NumericUpDown control, int value)
        {
            decimal decimalValue = value;
            if (decimalValue < control.Minimum)
            {
                return control.Minimum;
            }

            if (decimalValue > control.Maximum)
            {
                return control.Maximum;
            }

            return decimalValue;
        }

        private static decimal Clamp(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }

            if (value > control.Maximum)
            {
                return control.Maximum;
            }

            return value;
        }

        private static AgentConfiguration CloneAgentConfiguration(AgentConfiguration? source)
        {
            var configuration = new AgentConfiguration();
            if (source == null)
            {
                return configuration;
            }

            configuration.DefaultAgent = source.DefaultAgent ?? string.Empty;
            configuration.Agents = source.Agents?
                .Select(CloneAgent)
                .ToList()
                ?? new System.Collections.Generic.List<AgentConfig>();

            return configuration;
        }

        private static AgentConfig CloneAgent(AgentConfig source)
        {
            return new AgentConfig
            {
                Name = source.Name ?? string.Empty,
                Type = source.Type ?? string.Empty,
                ApiKey = source.ApiKey ?? string.Empty,
                ApiEndpoint = source.ApiEndpoint ?? string.Empty,
                Model = source.Model ?? string.Empty,
                MaxTokens = source.MaxTokens,
                Temperature = source.Temperature,
                Enabled = source.Enabled,
                Priority = source.Priority
            };
        }
    }
}

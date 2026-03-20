/******************************************************************************
*
*                            柜台极速AI助手系统(CDMClaw) V1.0
*
*           Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.
*
*                             All Rights Reserved.
*
* ===========================================================================
*
* 文 件 名：MainForm.cs
* 模块名称：主窗体
* 功能说明：CDMClaw应用程序的主窗体，提供任务管理和AI交互功能的用户界面
* 作    者：AI Assistant
* 创建日期：2026-03-10
* 版 本 号：1.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-10    AI Assistant     初试版本
*
******************************************************************************/

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CDMClaw.Core;
using CDMClaw.Core.AI;
using CDMClaw.Core.WeWork;
using CDMClaw.Core.Pipeline;
using System.Text;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 任务内容控件封装类
    /// </summary>
    public class TaskContentControls
    {
        public Label? TaskNameLabel { get; set; }
        public TextBox? TaskNameTextBox { get; set; }
        public Label? DeveloperLabel { get; set; }
        public TextBox? DeveloperTextBox { get; set; }
        public Label? RequirementStatusLabel { get; set; }
        public TextBox? RequirementStatusTextBox { get; set; }
        public Label? AgentLabel { get; set; }
        public ComboBox? TaskAgentComboBox { get; set; }
        public Label? DescriptionLabel { get; set; }
        public TextBox? TaskDescriptionTextBox { get; set; }
        public Button? ExecuteButton { get; set; }
        public Button? StopButton { get; set; }
        public Label? ResultLabel { get; set; }
        public ConsoleControl? ResultConsole { get; set; }
        public Label? LogLabel { get; set; }
        public TextBox? LogTextBox { get; set; }
        public Label? StatusLabel2 { get; set; }
        public ProgressBar? ProgressBar { get; set; }
    }

    /// <summary>
    /// 主窗体，提供任务管理和AI交互功能的用户界面
    /// </summary>
    public partial class MainForm : Form
    {
        private CDMClawApp? _app;
        private readonly List<TaskInfo> _tasks = new List<TaskInfo>();
        private readonly List<CancellationTokenSource?> _taskCancellations = new List<CancellationTokenSource?>();
        private readonly Dictionary<int, PipelineManager> _pipelineManagers = new Dictionary<int, PipelineManager>();
        private int _selectedTaskIndex = 0;
        private readonly Dictionary<string, TabPage> _agentTypeTabPages = new Dictionary<string, TabPage>();
        private readonly Dictionary<string, TaskContentControls> _tabPageControls = new Dictionary<string, TaskContentControls>();
        private readonly HttpTaskSourceClient _taskSourceClient = new HttpTaskSourceClient();
        private readonly UserSettingsService _userSettingsService = new UserSettingsService();
        private Configuration? _currentConfiguration;
        private UserSettingsProfile _currentUserSettings = new UserSettingsProfile();
        private const double InitialTaskGridWidthRatio = 0.40;
        private const int TaskGridUuidColumnIndex = 0;
        private const int TaskGridRequirementIdColumnIndex = 1;
        private const int TaskGridProductIdColumnIndex = 2;
        private const int TaskGridDeveloperColumnIndex = 3;
        private const int TaskGridRequirementStatusColumnIndex = 4;
        private const int TaskGridDescriptionColumnIndex = 5;
        private const int TaskGridDetailColumnIndex = 6;
        private const int TaskGridStatusColumnIndex = 7;
        private const int TaskGridRequirementTimeColumnIndex = 8;

        /*******************************************************************************
        * 函数名称：MainForm
        * 函数描述：主窗体构造函数
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：无
        ******************************************************************************/
        public MainForm()
        {
            InitializeComponent();
            ConfigureTaskGridColumns();
            ApplyInitialSplitLayout();
            InitializeTasks();
            taskGridView.SelectionChanged += TaskGridView_SelectionChanged;
            taskContentTabControl.SelectedIndexChanged += TaskContentTabControl_SelectedIndexChanged;
        }

        private void TaskContentTabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateTaskDetails();
        }

        private void ConfigureTaskGridColumns()
        {
            ConfigureTaskGridColumn("uuidColumn", "UUID", 16F, 110);
            ConfigureTaskGridColumn("requirementIdColumn", "需求ID", 12F, 90);
            ConfigureTaskGridColumn("productIdColumn", "产品ID", 10F, 90);
            ConfigureTaskGridColumn("developerColumn", "开发人员", 12F, 100);
            ConfigureTaskGridColumn("requirementStatusColumn", "需求状态", 10F, 90);
            ConfigureTaskGridColumn("descriptionColumn", "任务描述", 24F, 180);
            ConfigureTaskGridColumn("detailColumn", "任务详情", 18F, 160);
            ConfigureTaskGridColumn("statusColumn", "执行状态", 8F, 85);
            ConfigureTaskGridColumn("requirementTimeColumn", "需求时间", 10F, 120);
        }

        private void ConfigureTaskGridColumn(string columnName, string headerText, float fillWeight, int minimumWidth)
        {
            if (!taskGridView.Columns.Contains(columnName))
            {
                return;
            }

            var column = taskGridView.Columns[columnName];
            column.HeaderText = headerText;
            column.FillWeight = fillWeight;
            column.MinimumWidth = minimumWidth;
        }

        /*******************************************************************************
        * 函数名称：MainForm_Load
        * 函数描述：窗体加载事件处理
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        ******************************************************************************/
        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyInitialSplitLayout();
                UpdateStatus("正在初始化CDMClaw系统...");

                // 加载配置文件
                var config = LoadConfiguration();
                if (config == null)
                {
                    MessageBox.Show("无法加载配置文件", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _currentConfiguration = config;

                // 创建并初始化应用程序实例
                _app = new CDMClawApp();
                await _app.InitializeAsync(config.AgentConfig, config.WeWorkConfigs, config.DefaultWeWork, false);

                // 更新Agent下拉列表
                UpdateAgentComboBoxes();

                await LoadUserSettingsAsync(showErrors: true);
                await EnsureTaskSourceConfiguredAsync(promptIfInvalid: true);
                await LoadTasksFromConfiguredSourceAsync(showMessageOnEmpty: false, showErrors: true);

                UpdateStatus("初始化完成");
                connectionStatus.Text = "连接状态 - 正在检测连接...";

                // 异步更新连接状态
                _ = Task.Run(async () =>
                {
                    await Task.Delay(500);
                    await UpdateConnectionStatusAsync();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("初始化失败");
            }
        }

        /*******************************************************************************
        * 函数名称：MainForm_Shown
        * 函数描述：窗体显示事件处理，在窗体完全显示后启动控制台
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        ******************************************************************************/
        private void MainForm_Shown(object? sender, EventArgs e)
        {
            //// AI 2026-03-11: 在窗体显示后启动原生命令窗口
            //if (!resultConsole.StartConsole())
            //{
            //    MessageBox.Show("无法启动命令窗口，结果将显示在文本框中", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
        }

        /*******************************************************************************
        * 函数名称：LoadConfiguration
        * 函数描述：从配置文件加载配置
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Configuration? - 配置对象
        ******************************************************************************/
        private Configuration? LoadConfiguration()
        {
            return ConfigurationStore.Load();
        }

        /*******************************************************************************
        * 函数名称：UpdateAgentComboBoxes
        * 函数描述：更新任务面板中的Agent选择下拉框
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void UpdateAgentComboBoxes()
        {
            if (_app == null) return;

            // 获取所有agents并按类型分组
            var agents = _app.AgentManager.GetAllAgents();
            var agentsByType = new Dictionary<string, List<IAIAgent>>();
            
            foreach (var agent in agents)
            {
                if (!agentsByType.ContainsKey(agent.AgentType))
                {
                    agentsByType[agent.AgentType] = new List<IAIAgent>();
                }
                agentsByType[agent.AgentType].Add(agent);
            }

            // 清除现有的TabPage
            taskContentTabControl.TabPages.Clear();
            _agentTypeTabPages.Clear();
            _tabPageControls.Clear();

            // 为每个agent类型创建TabPage
            foreach (var agentType in agentsByType.Keys)
            {
                var tabPage = new TabPage(agentType);
                _agentTypeTabPages[agentType] = tabPage;

                // 创建该TabPage的控件
                var controls = CreateTaskContentControlsForTabPage(agentType, agentsByType[agentType]);
                _tabPageControls[agentType] = controls;

                // 将控件添加到TabPage
                if (controls.TaskNameLabel != null) tabPage.Controls.Add(controls.TaskNameLabel);
                if (controls.TaskNameTextBox != null) tabPage.Controls.Add(controls.TaskNameTextBox);
                if (controls.DeveloperLabel != null) tabPage.Controls.Add(controls.DeveloperLabel);
                if (controls.DeveloperTextBox != null) tabPage.Controls.Add(controls.DeveloperTextBox);
                if (controls.RequirementStatusLabel != null) tabPage.Controls.Add(controls.RequirementStatusLabel);
                if (controls.RequirementStatusTextBox != null) tabPage.Controls.Add(controls.RequirementStatusTextBox);
                if (controls.AgentLabel != null) tabPage.Controls.Add(controls.AgentLabel);
                if (controls.TaskAgentComboBox != null) tabPage.Controls.Add(controls.TaskAgentComboBox);
                if (controls.DescriptionLabel != null) tabPage.Controls.Add(controls.DescriptionLabel);
                if (controls.TaskDescriptionTextBox != null) tabPage.Controls.Add(controls.TaskDescriptionTextBox);
                if (controls.ExecuteButton != null) tabPage.Controls.Add(controls.ExecuteButton);
                if (controls.StopButton != null) tabPage.Controls.Add(controls.StopButton);
                if (controls.ResultLabel != null) tabPage.Controls.Add(controls.ResultLabel);
                if (controls.ResultConsole != null) tabPage.Controls.Add(controls.ResultConsole);
                if (controls.LogLabel != null) tabPage.Controls.Add(controls.LogLabel);
                if (controls.LogTextBox != null) tabPage.Controls.Add(controls.LogTextBox);
                if (controls.StatusLabel2 != null) tabPage.Controls.Add(controls.StatusLabel2);
                if (controls.ProgressBar != null) tabPage.Controls.Add(controls.ProgressBar);

                // 让控件宽度随TabPage自适应
                tabPage.Resize += (s, e) =>
                {
                    int margin = 20;
                    int baseX = 100;
                    int availableWidth = Math.Max(200, tabPage.ClientSize.Width - baseX - margin);

                    if (controls.TaskNameTextBox != null) controls.TaskNameTextBox.Width = availableWidth;
                    if (controls.DeveloperTextBox != null) controls.DeveloperTextBox.Width = availableWidth;
                    if (controls.RequirementStatusTextBox != null) controls.RequirementStatusTextBox.Width = availableWidth;
                    if (controls.TaskAgentComboBox != null) controls.TaskAgentComboBox.Width = availableWidth;
                    if (controls.TaskDescriptionTextBox != null) controls.TaskDescriptionTextBox.Width = availableWidth;

                    if (controls.ResultConsole != null)
                    {
                        controls.ResultConsole.Width = Math.Max(200, tabPage.ClientSize.Width - margin * 2);
                    }
                    if (controls.LogTextBox != null)
                    {
                        controls.LogTextBox.Width = Math.Max(200, tabPage.ClientSize.Width - margin * 2);
                    }

                    if (controls.ProgressBar != null)
                    {
                        int buttonsWidth = 105 + 75 + 20; // stop button X + width + space
                        controls.ProgressBar.Width = Math.Max(200, tabPage.ClientSize.Width - buttonsWidth - margin);
                    }
                };

                taskContentTabControl.TabPages.Add(tabPage);
            }

            // 如果有TabPage，选择第一个，或匹配当前任务的Agent类型
            if (taskContentTabControl.TabPages.Count > 0)
            {
                if (_tasks.Count > _selectedTaskIndex)
                {
                    var currentTask = _tasks[_selectedTaskIndex];
                    var agent = _app?.AgentManager.GetAgent(currentTask.AgentName);
                    var currentType = agent?.AgentType;
                    if (!string.IsNullOrEmpty(currentType) && _agentTypeTabPages.TryGetValue(currentType, out var targetPage))
                    {
                        taskContentTabControl.SelectedTab = targetPage;
                    }
                    else
                    {
                        taskContentTabControl.SelectedIndex = 0;
                    }
                }
                else
                {
                    taskContentTabControl.SelectedIndex = 0;
                }
            }
        }

        /*******************************************************************************
        * 函数名称：CreateTaskContentControlsForTabPage
        * 函数描述：为指定的agent类型创建任务内容控件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           agentType - agent类型
        *           agents - 该类型的agents列表
        * 返回结果：TaskContentControls - 控件集合
        ******************************************************************************/
        private TaskContentControls CreateTaskContentControlsForTabPage(string agentType, List<IAIAgent> agents)
        {
            var controls = new TaskContentControls();

            // 任务名称标签
            controls.TaskNameLabel = new Label();
            controls.TaskNameLabel.AutoSize = true;
            controls.TaskNameLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.TaskNameLabel.Location = new System.Drawing.Point(20, 20);
            controls.TaskNameLabel.Name = $"taskNameLabel_{agentType}";
            controls.TaskNameLabel.Size = new System.Drawing.Size(72, 19);
            controls.TaskNameLabel.TabIndex = 0;
            controls.TaskNameLabel.Text = "任务名称";

            // 任务名称文本框
            controls.TaskNameTextBox = new TextBox();
            controls.TaskNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            controls.TaskNameTextBox.Location = new System.Drawing.Point(100, 15);
            controls.TaskNameTextBox.Name = $"taskNameTextBox_{agentType}";
            controls.TaskNameTextBox.Size = new System.Drawing.Size(760, 27);
            controls.TaskNameTextBox.TabIndex = 1;

            // 开发人员标签
            controls.DeveloperLabel = new Label();
            controls.DeveloperLabel.AutoSize = true;
            controls.DeveloperLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.DeveloperLabel.Location = new System.Drawing.Point(20, 55);
            controls.DeveloperLabel.Name = $"developerLabel_{agentType}";
            controls.DeveloperLabel.Size = new System.Drawing.Size(72, 19);
            controls.DeveloperLabel.TabIndex = 2;
            controls.DeveloperLabel.Text = "开发人员";

            // 开发人员文本框
            controls.DeveloperTextBox = new TextBox();
            controls.DeveloperTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            controls.DeveloperTextBox.Location = new System.Drawing.Point(100, 50);
            controls.DeveloperTextBox.Name = $"developerTextBox_{agentType}";
            controls.DeveloperTextBox.ReadOnly = true;
            controls.DeveloperTextBox.Size = new System.Drawing.Size(760, 27);
            controls.DeveloperTextBox.TabIndex = 3;

            // 需求状态标签
            controls.RequirementStatusLabel = new Label();
            controls.RequirementStatusLabel.AutoSize = true;
            controls.RequirementStatusLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.RequirementStatusLabel.Location = new System.Drawing.Point(20, 90);
            controls.RequirementStatusLabel.Name = $"requirementStatusLabel_{agentType}";
            controls.RequirementStatusLabel.Size = new System.Drawing.Size(72, 19);
            controls.RequirementStatusLabel.TabIndex = 4;
            controls.RequirementStatusLabel.Text = "需求状态";

            // 需求状态文本框
            controls.RequirementStatusTextBox = new TextBox();
            controls.RequirementStatusTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            controls.RequirementStatusTextBox.Location = new System.Drawing.Point(100, 85);
            controls.RequirementStatusTextBox.Name = $"requirementStatusTextBox_{agentType}";
            controls.RequirementStatusTextBox.ReadOnly = true;
            controls.RequirementStatusTextBox.Size = new System.Drawing.Size(760, 27);
            controls.RequirementStatusTextBox.TabIndex = 5;

            // Agent标签
            controls.AgentLabel = new Label();
            controls.AgentLabel.AutoSize = true;
            controls.AgentLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.AgentLabel.Location = new System.Drawing.Point(20, 125);
            controls.AgentLabel.Name = $"agentLabel_{agentType}";
            controls.AgentLabel.Size = new System.Drawing.Size(36, 19);
            controls.AgentLabel.TabIndex = 6;
            controls.AgentLabel.Text = "Agent";

            // Agent选择下拉框
            controls.TaskAgentComboBox = new ComboBox();
            controls.TaskAgentComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            controls.TaskAgentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            controls.TaskAgentComboBox.FormattingEnabled = true;
            controls.TaskAgentComboBox.Location = new System.Drawing.Point(100, 120);
            controls.TaskAgentComboBox.Name = $"taskAgentComboBox_{agentType}";
            controls.TaskAgentComboBox.Size = new System.Drawing.Size(760, 28);
            controls.TaskAgentComboBox.TabIndex = 7;
            foreach (var agent in agents)
            {
                controls.TaskAgentComboBox.Items.Add(agent.Name);
            }
            if (controls.TaskAgentComboBox.Items.Count > 0)
            {
                controls.TaskAgentComboBox.SelectedIndex = 0;
            }

            // 描述标签
            controls.DescriptionLabel = new Label();
            controls.DescriptionLabel.AutoSize = true;
            controls.DescriptionLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.DescriptionLabel.Location = new System.Drawing.Point(20, 160);
            controls.DescriptionLabel.Name = $"descriptionLabel_{agentType}";
            controls.DescriptionLabel.Size = new System.Drawing.Size(72, 19);
            controls.DescriptionLabel.TabIndex = 8;
            controls.DescriptionLabel.Text = "任务描述";

            // 任务描述文本框
            controls.TaskDescriptionTextBox = new TextBox();
            controls.TaskDescriptionTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            controls.TaskDescriptionTextBox.Location = new System.Drawing.Point(100, 155);
            controls.TaskDescriptionTextBox.Multiline = true;
            controls.TaskDescriptionTextBox.Name = $"taskDescriptionTextBox_{agentType}";
            controls.TaskDescriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            controls.TaskDescriptionTextBox.Size = new System.Drawing.Size(760, 120);
            controls.TaskDescriptionTextBox.TabIndex = 9;

            // 执行按钮（左上角显示）
            controls.ExecuteButton = new Button();
            controls.ExecuteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            controls.ExecuteButton.Location = new System.Drawing.Point(20, 285);
            controls.ExecuteButton.Name = $"executeButton_{agentType}";
            controls.ExecuteButton.Size = new System.Drawing.Size(75, 30);
            controls.ExecuteButton.TabIndex = 10;
            controls.ExecuteButton.Text = "执行";
            controls.ExecuteButton.UseVisualStyleBackColor = true;
            controls.ExecuteButton.Click += (sender, e) => ExecuteSelectedTask();

            // 停止按钮（紧邻执行按钮）
            controls.StopButton = new Button();
            controls.StopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            controls.StopButton.Location = new System.Drawing.Point(105, 285);
            controls.StopButton.Name = $"stopButton_{agentType}";
            controls.StopButton.Size = new System.Drawing.Size(75, 30);
            controls.StopButton.TabIndex = 11;
            controls.StopButton.Text = "停止";
            controls.StopButton.UseVisualStyleBackColor = true;
            controls.StopButton.Click += (sender, e) => StopSelectedTask();

            // 结果标签
            controls.ResultLabel = new Label();
            controls.ResultLabel.AutoSize = true;
            controls.ResultLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.ResultLabel.Location = new System.Drawing.Point(20, 330);
            controls.ResultLabel.Name = $"resultLabel_{agentType}";
            controls.ResultLabel.Size = new System.Drawing.Size(72, 19);
            controls.ResultLabel.TabIndex = 12;
            controls.ResultLabel.Text = "执行结果";

            // 结果控制台
            controls.ResultConsole = new ConsoleControl();
            controls.ResultConsole.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            controls.ResultConsole.Location = new System.Drawing.Point(20, 355);
            controls.ResultConsole.Name = $"resultConsole_{agentType}";
            controls.ResultConsole.Size = new System.Drawing.Size(956, 120);
            controls.ResultConsole.TabIndex = 13;

            // 日志标签
            controls.LogLabel = new Label();
            controls.LogLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            controls.LogLabel.AutoSize = true;
            controls.LogLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            controls.LogLabel.Location = new System.Drawing.Point(20, 485);
            controls.LogLabel.Name = $"logLabel_{agentType}";
            controls.LogLabel.Size = new System.Drawing.Size(36, 19);
            controls.LogLabel.TabIndex = 14;
            controls.LogLabel.Text = "日志";

            // 日志文本框
            controls.LogTextBox = new TextBox();
            controls.LogTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Top)));
            controls.LogTextBox.Location = new System.Drawing.Point(20, 510);
            controls.LogTextBox.Multiline = true;
            controls.LogTextBox.Name = $"logTextBox_{agentType}";
            controls.LogTextBox.ReadOnly = true;
            controls.LogTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            controls.LogTextBox.Size = new System.Drawing.Size(956, 90);
            controls.LogTextBox.TabIndex = 15;


            // 状态标签
            controls.StatusLabel2 = new Label();
            controls.StatusLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            controls.StatusLabel2.AutoSize = true;
            controls.StatusLabel2.Location = new System.Drawing.Point(20, 610);
            controls.StatusLabel2.Name = $"statusLabel2_{agentType}";
            controls.StatusLabel2.Size = new System.Drawing.Size(47, 17);
            controls.StatusLabel2.TabIndex = 16;
            controls.StatusLabel2.Text = "就绪";

            // 进度条（位于执行/停止按钮右侧）
            controls.ProgressBar = new ProgressBar();
            controls.ProgressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            controls.ProgressBar.Location = new System.Drawing.Point(190, 285);
            controls.ProgressBar.Name = $"progressBar_{agentType}";
            controls.ProgressBar.Size = new System.Drawing.Size(650, 23);
            controls.ProgressBar.TabIndex = 17;

            return controls;
        }

        /*******************************************************************************
        * 函数名称：GetCurrentTabPageControls
        * 函数描述：获取当前选中TabPage的控件
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：TaskContentControls - 当前TabPage的控件集合
        ******************************************************************************/
        private TaskContentControls? GetCurrentTabPageControls()
        {
            var currentTabPage = taskContentTabControl.SelectedTab;
            if (currentTabPage == null || !_tabPageControls.ContainsKey(currentTabPage.Text))
            {
                return null;
            }
            return _tabPageControls[currentTabPage.Text];
        }

        /*******************************************************************************
        * 函数名称：UpdateConnectionStatusAsync
        * 函数描述：异步测试所有Agent的连接状态
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task - 异步任务
        ******************************************************************************/
        private async Task UpdateConnectionStatusAsync()
        {
            try
            {
                if (_app == null) return;

                // AI 2026-03-11: 使用Task.Run将耗时操作放到后台线程执行
                var results = await Task.Run(async () =>
                    await _app.AgentManager.TestAllConnectionsAsync());

                var status = new System.Collections.Generic.List<string>();

                foreach (var kvp in results)
                {
                    status.Add($"{kvp.Key}: {(kvp.Value ? "已连接" : "未连接")}");
                }

                RunOnUi(() =>
                {
                    connectionStatus.Text = string.Join(" | ", status);
                });
            }
            catch (Exception ex)
            {
                RunOnUi(() =>
                {
                    connectionStatus.Text = $"获取连接状态失败: {ex.Message}";
                });
            }
        }

        /*******************************************************************************
        * 函数名称：UpdateStatus
        * 函数描述：更新状态栏文本
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           status - 状态文本
        * 返回结果：void
        ******************************************************************************/
        private void UpdateStatus(string status)
        {
            statusLabel.Text = status;
        }

        private Task EnsureTaskSourceConfiguredAsync(bool promptIfInvalid)
        {
            if (_currentConfiguration == null)
            {
                return Task.CompletedTask;
            }

            _currentConfiguration.TaskSource ??= new TaskSourceConfiguration();

            if (_currentConfiguration.TaskSource.IsValid() || !promptIfInvalid)
            {
                return Task.CompletedTask;
            }

            using var dialog = new TaskSourceSettingsDialog(_currentConfiguration.TaskSource);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                UpdateStatus("HTTP task source is not configured. Remote task loading was skipped.");
                return Task.CompletedTask;
            }

            _currentConfiguration.TaskSource = dialog.TaskSource;
            ConfigurationStore.Save(_currentConfiguration);
            return Task.CompletedTask;
        }

        private async Task LoadTasksFromConfiguredSourceAsync(bool showMessageOnEmpty, bool showErrors)
        {
            if (_currentConfiguration?.TaskSource == null)
            {
                return;
            }

            var taskSource = _currentConfiguration.TaskSource;
            if (!taskSource.Enabled)
            {
                UpdateStatus("HTTP task source is disabled");
                return;
            }

            if (!taskSource.IsValid())
            {
                UpdateStatus("HTTP task source configuration is incomplete");
                return;
            }

            try
            {
                UpdateStatus("Loading tasks from HTTP service...");

                var tasks = await _taskSourceClient.LoadTasksAsync(taskSource, GetDefaultTaskAgentName());
                ReplaceTasks(tasks);

                if (tasks.Count == 0)
                {
                    if (showMessageOnEmpty)
                    {
                        MessageBox.Show("The HTTP service returned no task data.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    UpdateStatus("No tasks were returned from the HTTP service");
                    return;
                }

                UpdateStatus($"Loaded {tasks.Count} tasks from HTTP service");
            }
            catch (Exception ex)
            {
                if (showErrors)
                {
                    MessageBox.Show($"Failed to load tasks from HTTP service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                UpdateStatus($"Failed to load tasks from HTTP service: {ex.Message}");
            }
        }

        private void ReplaceTasks(IReadOnlyList<TaskInfo> tasks)
        {
            StopAllTasks();
            InitializeTasks();

            foreach (var task in tasks)
            {
                _tasks.Add(task);
                _taskCancellations.Add(null);
            }

            RefreshTaskGrid();

            if (_tasks.Count > 0)
            {
                _selectedTaskIndex = 0;
                SelectTaskGridRow(0);
                UpdateTaskDetails();
            }
        }

        private void ShowTaskSourceSettings()
        {
            if (_currentConfiguration == null)
            {
                MessageBox.Show("配置尚未加载完成。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new TaskSourceSettingsDialog(_currentConfiguration.TaskSource);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _currentConfiguration.TaskSource = dialog.TaskSource;
            ConfigurationStore.Save(_currentConfiguration);
            UpdateStatus("Task source configuration saved");

            _ = LoadTasksFromConfiguredSourceAsync(showMessageOnEmpty: true, showErrors: true);
        }

        private async Task LoadUserSettingsAsync(bool showErrors)
        {
            if (_currentConfiguration == null)
            {
                return;
            }

            string userId = (_currentConfiguration.CurrentUserId ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(userId))
            {
                _currentUserSettings = new UserSettingsProfile();
                return;
            }

            try
            {
                _currentUserSettings = await _userSettingsService.LoadAsync(_currentConfiguration, userId);
            }
            catch (Exception ex)
            {
                _currentUserSettings = new UserSettingsProfile
                {
                    UserId = userId
                };

                if (showErrors)
                {
                    MessageBox.Show($"加载用户设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task ShowUserSettingsAsync()
        {
            if (_currentConfiguration == null)
            {
                MessageBox.Show("配置尚未加载完成。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_currentConfiguration.CurrentUserId))
            {
                await LoadUserSettingsAsync(showErrors: true);
            }

            using var dialog = new UserSettingsDialog(_currentUserSettings);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _currentConfiguration.CurrentUserId = dialog.Settings.UserId;
                await _userSettingsService.SaveAsync(_currentConfiguration, dialog.Settings);
                ConfigurationStore.Save(_currentConfiguration);
                _currentUserSettings = dialog.Settings;
                UpdateStatus($"已保存用户设置：{_currentUserSettings.UserId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存用户设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus($"保存用户设置失败: {ex.Message}");
            }
        }

        private string GetDefaultTaskAgentName()
        {
            return _app?.AgentManager.GetDefaultAgent()?.Name ?? string.Empty;
        }

        private string GetTaskRequirementId(TaskInfo task)
        {
            return !string.IsNullOrWhiteSpace(task.RequirementId) ? task.RequirementId : task.Name;
        }

        private string GetTaskDeveloperName(TaskInfo task)
        {
            return task.DeveloperName ?? string.Empty;
        }

        private string GetTaskRequirementStatus(TaskInfo task)
        {
            return task.RequirementStatus ?? string.Empty;
        }

        private string GetTaskSummary(TaskInfo task)
        {
            string summary = !string.IsNullOrWhiteSpace(task.SummaryText)
                ? task.SummaryText
                : (!string.IsNullOrWhiteSpace(task.Description) ? task.Description : task.Name);
            return GetShortDescription(summary);
        }

        private string GetTaskDetail(TaskInfo task)
        {
            if (!string.IsNullOrWhiteSpace(task.DetailText))
            {
                return task.DetailText;
            }

            return !string.IsNullOrWhiteSpace(task.Description) ? task.Description : task.Name;
        }

        private bool _suppressTaskGridSelectionChanged = false;

        private void InitializeTasks()
        {
            _tasks.Clear();
            _taskCancellations.Clear();
            _pipelineManagers.Clear();
            ClearTaskGrid();
            _selectedTaskIndex = 0;
            ClearTaskDetails();
        }

        private void ApplyInitialSplitLayout()
        {
            int availableWidth = splitContainer.Width - splitContainer.SplitterWidth;
            int targetWidth = (int)(availableWidth * InitialTaskGridWidthRatio);
            int minWidth = splitContainer.Panel1MinSize;
            int maxWidth = availableWidth - splitContainer.Panel2MinSize;

            if (maxWidth < minWidth)
            {
                return;
            }

            splitContainer.SplitterDistance = Math.Max(minWidth, Math.Min(targetWidth, maxWidth));
        }

        private void ClearTaskGrid()
        {
            _suppressTaskGridSelectionChanged = true;
            taskGridView.Rows.Clear();
            _suppressTaskGridSelectionChanged = false;
        }

        private void RefreshTaskGrid()
        {
            _suppressTaskGridSelectionChanged = true;
            taskGridView.Rows.Clear();

            for (int i = 0; i < _tasks.Count; i++)
            {
                var task = _tasks[i];
                var rowIndex = taskGridView.Rows.Add(
                    task.Id,
                    GetTaskRequirementId(task),
                    task.ProductId,
                    GetTaskDeveloperName(task),
                    GetTaskRequirementStatus(task),
                    GetTaskSummary(task),
                    GetTaskDetail(task),
                    task.Status.ToString(),
                    task.CreatedTime.ToString("yyyy-MM-dd HH:mm:ss"));
                taskGridView.Rows[rowIndex].Tag = i;
            }

            SelectTaskGridRow(_selectedTaskIndex);
            _suppressTaskGridSelectionChanged = false;
        }

        private void RefreshTaskGridRow(int index)
        {
            if (index < 0 || index >= _tasks.Count) return;
            if (index >= taskGridView.Rows.Count) return;

            var row = taskGridView.Rows[index];
            var task = _tasks[index];
            row.Cells[TaskGridUuidColumnIndex].Value = task.Id;
            row.Cells[TaskGridRequirementIdColumnIndex].Value = GetTaskRequirementId(task);
            row.Cells[TaskGridProductIdColumnIndex].Value = task.ProductId;
            row.Cells[TaskGridDeveloperColumnIndex].Value = GetTaskDeveloperName(task);
            row.Cells[TaskGridRequirementStatusColumnIndex].Value = GetTaskRequirementStatus(task);
            row.Cells[TaskGridDescriptionColumnIndex].Value = GetTaskSummary(task);
            row.Cells[TaskGridDetailColumnIndex].Value = GetTaskDetail(task);
            row.Cells[TaskGridStatusColumnIndex].Value = task.Status.ToString();
            row.Cells[TaskGridRequirementTimeColumnIndex].Value = task.CreatedTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void SelectTaskGridRow(int index)
        {
            if (index < 0 || index >= taskGridView.Rows.Count) return;
            _suppressTaskGridSelectionChanged = true;
            taskGridView.ClearSelection();
            taskGridView.Rows[index].Selected = true;
            _suppressTaskGridSelectionChanged = false;
        }

        private string GetShortDescription(string description)
        {
            if (string.IsNullOrEmpty(description)) return string.Empty;
            var firstLine = description.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
            if (firstLine.Length <= 80) return firstLine;
            return firstLine.Substring(0, 80) + "...";
        }

        /*******************************************************************************
        * 函数名称：ClearTaskDetails
        * 函数描述：清空任务详情显示
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void ClearTaskDetails()
        {
            // 获取当前选中TabPage的控件
            var currentTabPage = taskContentTabControl.SelectedTab;
            if (currentTabPage == null || !_tabPageControls.ContainsKey(currentTabPage.Text))
            {
                return;
            }

            var controls = _tabPageControls[currentTabPage.Text];

            if (controls.TaskNameTextBox != null)
                controls.TaskNameTextBox.Text = string.Empty;
            if (controls.DeveloperTextBox != null)
                controls.DeveloperTextBox.Text = string.Empty;
            if (controls.RequirementStatusTextBox != null)
                controls.RequirementStatusTextBox.Text = string.Empty;
            if (controls.TaskDescriptionTextBox != null)
                controls.TaskDescriptionTextBox.Text = string.Empty;
            if (controls.ResultConsole != null)
                controls.ResultConsole.ClearConsole();
            if (controls.LogTextBox != null)
                controls.LogTextBox.Text = string.Empty;
            
            if (controls.TaskAgentComboBox != null && controls.TaskAgentComboBox.Items.Count > 0)
            {
                controls.TaskAgentComboBox.SelectedIndex = 0;
            }
        }

        /*******************************************************************************
        * 函数名称：TaskBarControl1_TaskSelected
        * 函数描述：任务栏选择事件处理，启动对应任务的管道交互
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private async void TaskGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressTaskGridSelectionChanged) return;

            if (taskGridView.SelectedRows.Count == 0) return;

            var selectedRow = taskGridView.SelectedRows[0];
            if (selectedRow.Tag is not int newIndex) return;

            // 如果选择的任务索引没有变化，直接返回
            if (newIndex == _selectedTaskIndex) return;

            SaveCurrentTaskFromUI();
            _selectedTaskIndex = newIndex;

            // 切换到对应Agent类型的Tab页
            if (_tasks.Count > _selectedTaskIndex)
            {
                var selectedTask = _tasks[_selectedTaskIndex];
                var agent = _app?.AgentManager.GetAgent(selectedTask.AgentName);
                var agentType = agent?.AgentType ?? string.Empty;
                if (!string.IsNullOrEmpty(agentType) && _agentTypeTabPages.TryGetValue(agentType, out var tabPage))
                {
                    taskContentTabControl.SelectedTab = tabPage;
                }
            }

            UpdateTaskDetails();

            // AI 2026-03-11: 启动该任务的管道交互
            await StartPipelineForTask(_selectedTaskIndex);
        }

        /*******************************************************************************
        * 函数名称：SaveCurrentTaskFromUI
        * 函数描述：保存当前UI中的任务信息到数据模型
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void SaveCurrentTaskFromUI()
        {
            // 如果没有任务，直接返回
            if (_tasks.Count == 0 || _selectedTaskIndex < 0 || _selectedTaskIndex >= _tasks.Count) return;

            var task = _tasks[_selectedTaskIndex];

            // 获取当前选中TabPage的控件
            var currentTabPage = taskContentTabControl.SelectedTab;
            if (currentTabPage == null || !_tabPageControls.ContainsKey(currentTabPage.Text))
            {
                return;
            }

            var controls = _tabPageControls[currentTabPage.Text];

            task.Name = controls.TaskNameTextBox?.Text ?? string.Empty;
            task.Description = controls.TaskDescriptionTextBox?.Text ?? string.Empty;
            task.AgentName = controls.TaskAgentComboBox?.Text ?? string.Empty;
            RefreshTaskGridRow(_selectedTaskIndex);
        }

        private void UpdateTaskDetails()
        {
            // 如果没有任务，清空显示
            if (_tasks.Count == 0 || _selectedTaskIndex < 0 || _selectedTaskIndex >= _tasks.Count)
            {
                ClearTaskDetails();
                return;
            }

            var task = _tasks[_selectedTaskIndex];

            // 获取当前选中TabPage的控件
            var controls = GetCurrentTabPageControls();
            if (controls == null)
            {
                return;
            }

            if (controls.TaskNameTextBox != null)
                controls.TaskNameTextBox.Text = task.Name;
            if (controls.DeveloperTextBox != null)
                controls.DeveloperTextBox.Text = GetTaskDeveloperName(task);
            if (controls.RequirementStatusTextBox != null)
                controls.RequirementStatusTextBox.Text = GetTaskRequirementStatus(task);
            if (controls.TaskDescriptionTextBox != null)
                controls.TaskDescriptionTextBox.Text = task.Description;

            if (controls.TaskAgentComboBox != null && controls.TaskAgentComboBox.Items.Count > 0)
            {
                if (!string.IsNullOrEmpty(task.AgentName) && controls.TaskAgentComboBox.Items.Contains(task.AgentName))
                {
                    controls.TaskAgentComboBox.SelectedItem = task.AgentName;
                }
                else
                {
                    controls.TaskAgentComboBox.SelectedIndex = 0;
                    task.AgentName = controls.TaskAgentComboBox.Text;
                }
            }

            if (controls.ResultConsole != null)
            {
                controls.ResultConsole.ClearConsole();
                if (!string.IsNullOrEmpty(task.Result))
                {
                    controls.ResultConsole.WriteText(task.Result);
                }
            }
            if (controls.LogTextBox != null)
                controls.LogTextBox.Text = string.Join(Environment.NewLine, task.Logs);
            UpdateStatusDisplay(task, controls);
        }

        private void UpdateStatusDisplay(TaskInfo task, TaskContentControls? controls = null)
        {
            var statusLabel = controls?.StatusLabel2 ?? statusLabel2;
            var executeBtn = controls?.ExecuteButton ?? executeButton;
            var stopBtn = controls?.StopButton ?? stopButton;
            var progressBarControl = controls?.ProgressBar ?? progressBar;

            switch (task.Status)
            {
                case TaskAIStatus.Pending:
                    if (statusLabel != null) statusLabel.Text = "Pending";
                    if (statusLabel != null) statusLabel.ForeColor = System.Drawing.Color.Gray;
                    if (executeBtn != null) executeBtn.Enabled = true;
                    if (stopBtn != null) stopBtn.Enabled = false;
                    if (progressBarControl != null)
                    {
                        progressBarControl.Style = ProgressBarStyle.Blocks;
                        progressBarControl.Value = 0;
                    }
                    break;
                case TaskAIStatus.Running:
                    if (statusLabel != null) statusLabel.Text = "Running";
                    if (statusLabel != null) statusLabel.ForeColor = System.Drawing.Color.Blue;
                    if (executeBtn != null) executeBtn.Enabled = false;
                    if (stopBtn != null) stopBtn.Enabled = true;
                    if (progressBarControl != null) progressBarControl.Style = ProgressBarStyle.Marquee;
                    break;
                case TaskAIStatus.Completed:
                    if (statusLabel != null) statusLabel.Text = "Completed";
                    if (statusLabel != null) statusLabel.ForeColor = System.Drawing.Color.Green;
                    if (executeBtn != null) executeBtn.Enabled = true;
                    if (stopBtn != null) stopBtn.Enabled = false;
                    if (progressBarControl != null)
                    {
                        progressBarControl.Style = ProgressBarStyle.Blocks;
                        progressBarControl.Value = 100;
                    }
                    break;
                case TaskAIStatus.Cancelled:
                    if (statusLabel != null) statusLabel.Text = "Cancelled";
                    if (statusLabel != null) statusLabel.ForeColor = System.Drawing.Color.Orange;
                    if (executeBtn != null) executeBtn.Enabled = true;
                    if (stopBtn != null) stopBtn.Enabled = false;
                    if (progressBarControl != null)
                    {
                        progressBarControl.Style = ProgressBarStyle.Blocks;
                        progressBarControl.Value = 0;
                    }
                    break;
                case TaskAIStatus.Failed:
                    if (statusLabel != null) statusLabel.Text = "Failed";
                    if (statusLabel != null) statusLabel.ForeColor = System.Drawing.Color.Red;
                    if (executeBtn != null) executeBtn.Enabled = true;
                    if (stopBtn != null) stopBtn.Enabled = false;
                    if (progressBarControl != null)
                    {
                        progressBarControl.Style = ProgressBarStyle.Blocks;
                        progressBarControl.Value = 0;
                    }
                    break;
            }
        }

        private void AppendLog(TaskInfo task, string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            task.Logs.Add(entry);

            RunOnUi(() =>
            {
                if (_tasks.Count > _selectedTaskIndex && ReferenceEquals(task, _tasks[_selectedTaskIndex]))
                {
                    logTextBox.AppendText(entry + Environment.NewLine);
                    logTextBox.ScrollToCaret();
                }
            });
        }

        private void RunOnUi(Action action)
        {
            if (InvokeRequired)
            {
                BeginInvoke(action);
            }
            else
            {
                action();
            }
        }

        private void ExecuteSelectedTask()
        {
            SaveCurrentTaskFromUI();
            _ = ExecuteTaskAsync(_selectedTaskIndex);
        }

        private void StopSelectedTask()
        {
            CancelTask(_selectedTaskIndex);
        }

        private void CancelTask(int index)
        {
            if (index < 0 || index >= _tasks.Count) return;

            _taskCancellations[index]?.Cancel();

            // AI 2026-03-11: 停止并清理管道管理器
            if (_pipelineManagers.TryGetValue(index, out var pipeline))
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await pipeline.StopAsync();
                        pipeline.Dispose();
                    }
                    catch { }
                });
                _pipelineManagers.Remove(index);
            }

            var task = _tasks[index];
            if (task.Status == TaskAIStatus.Running)
            {
                task.Status = TaskAIStatus.Cancelled;
                AppendLog(task, "Task cancelled");
                RunOnUi(() =>
                {
                    if (index == _selectedTaskIndex)
                    {
                        UpdateStatusDisplay(task, GetCurrentTabPageControls());
                    }
                    RefreshTaskGridRow(index);
                });
            }
        }

        private async Task ExecuteTaskAsync(int index)
        {
            if (_app == null) return;
            if (index < 0 || index >= _tasks.Count) return;

            var task = _tasks[index];
            if (task.Status == TaskAIStatus.Running) return;

            if (index == _selectedTaskIndex)
            {
                SaveCurrentTaskFromUI();
            }

            _taskCancellations[index]?.Dispose();
            var cts = new CancellationTokenSource();
            _taskCancellations[index] = cts;

            // AI 2026-03-11: 清理旧的管道管理器
            if (_pipelineManagers.TryGetValue(index, out var oldPipeline))
            {
                oldPipeline.Dispose();
                _pipelineManagers.Remove(index);
            }

            task.Status = TaskAIStatus.Running;
            task.StartTime = DateTime.Now;
            task.EndTime = null;
            task.Result = string.Empty;
            task.Logs.Clear();

            RunOnUi(() =>
            {
                if (index == _selectedTaskIndex)
                {
                    var controls = GetCurrentTabPageControls();
                    if (controls?.ResultConsole != null)
                        controls.ResultConsole.ClearConsole();
                    if (controls?.LogTextBox != null)
                        controls.LogTextBox.Text = string.Empty;
                    UpdateStatusDisplay(task, controls);
                }
                RefreshTaskGridRow(index);
            });

            AppendLog(task, $"Task started: {task.Name}");
            if (!string.IsNullOrEmpty(task.AgentName))
            {
                AppendLog(task, $"Agent: {task.AgentName}");
            }

            try
            {
                // AI 2026-03-11: 通过CreateAgent接口创建Agent实例
                var agent = _app.AgentManager.GetAgent(task.AgentName);
                if (agent == null)
                {
                    task.Status = TaskAIStatus.Failed;
                    AppendLog(task, $"未找到Agent: {task.AgentName}");
                    RunOnUi(() =>
                    {
                        if (index == _selectedTaskIndex)
                        {
                            UpdateStatusDisplay(task, GetCurrentTabPageControls());
                            var controls = GetCurrentTabPageControls();
                            if (controls?.ResultConsole != null)
                                controls.ResultConsole.WriteText($"错误: 未找到Agent [{task.AgentName}]，请先在Agent配置中添加该Agent。" + Environment.NewLine);
                        }
                    });
                    return;
                }

                AppendLog(task, $"Agent类型: {agent.AgentType}");

                // AI 2026-03-11: 构建任务明细(包含所有任务信息作为上下文)
                string taskDetails = BuildTaskDetailsContext(index);
                string fullQuery = $"{taskDetails}\n用户请求: {task.Description}";

                // AI 2026-03-11: 使用带回调的方法处理请求,实现实时输出展示
                string? result = await Task.Run(async () =>
                {
                    StringBuilder outputBuffer = new StringBuilder();
                    return await _app.ProcessQueryWithCallbackAsync(
                        fullQuery,
                        task.AgentName,
                        onProgress: (chunk) =>
                        {
                            // AI 2026-03-11: 实时将Agent的管道输出显示到结果窗口
                            RunOnUi(() =>
                            {
                                if (index == _selectedTaskIndex && !cts.IsCancellationRequested)
                                {
                                     outputBuffer.Append(chunk);
                                     var controls = GetCurrentTabPageControls();
                                     if (controls?.ResultConsole != null)
                                         controls.ResultConsole.WriteText(chunk);
                                }
                            });
                        },
                        sendToWeWork: false);
                });

                if (cts.IsCancellationRequested)
                {
                    SetCancelledAfterRun(index);
                    return;
                }

                task.Result = result ?? string.Empty;
                task.Status = TaskAIStatus.Completed;
                task.EndTime = DateTime.Now;
                AppendLog(task, "Task completed");

                RunOnUi(() =>
                {
                    if (index == _selectedTaskIndex)
                    {
                        UpdateStatusDisplay(task, GetCurrentTabPageControls());
                    }
                });
            }
            catch (OperationCanceledException)
            {
                if (cts.IsCancellationRequested)
                {
                    SetCancelledAfterRun(index);
                }
            }
            catch (Exception ex)
            {
                if (cts.IsCancellationRequested)
                {
                    SetCancelledAfterRun(index);
                    return;
                }

                task.Status = TaskAIStatus.Failed;
                AppendLog(task, $"Task failed: {ex.Message}");
                RunOnUi(() =>
                {
                    if (index == _selectedTaskIndex)
                    {
                        UpdateStatusDisplay(task, GetCurrentTabPageControls());
                    }
                });
            }
            finally
            {
                // AI 2026-03-11: 任务完成后清理管道管理器
                if (_pipelineManagers.TryGetValue(index, out var pipeline))
                {
                    await Task.Run(() => pipeline.StopAsync());
                    pipeline.Dispose();
                    _pipelineManagers.Remove(index);
                }
            }
        }

        private void SetCancelledAfterRun(int index)
        {
            if (index < 0 || index >= _tasks.Count) return;

            var task = _tasks[index];
            task.Status = TaskAIStatus.Cancelled;
            AppendLog(task, "Task cancelled");

            RunOnUi(() =>
            {
                if (index == _selectedTaskIndex)
                {
                    UpdateStatusDisplay(task, GetCurrentTabPageControls());
                }
            });
        }

        // ==================== 菜单项事件处理 ====================

        private void NewTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewTask();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AgentSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAgentSettings();
        }

        private void RefreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAbout();
        }

        private void TaskListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTaskSourceSettings();
        }

        private async void UserSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await ShowUserSettingsAsync();
        }

        private void EditTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 编辑任务 - 待实现
        }

        // ==================== 工具栏按钮事件 ====================

        private void NewTaskButton_Click(object sender, EventArgs e)
        {
            CreateNewTask();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void AgentSettingsButton_Click(object sender, EventArgs e)
        {
            ShowAgentSettings();
        }

        private void TestAgentButton_Click(object sender, EventArgs e)
        {
            ShowTestAgentDialog();
        }

        private void TestAgentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTestAgentDialog();
        }

        private void ExecuteAllButton_Click(object sender, EventArgs e)
        {
            ExecuteAllTasks();
        }

        private void StopAllButton_Click(object sender, EventArgs e)
        {
            StopAllTasks();
        }

        private void ExecuteButton_Click(object sender, EventArgs e)
        {
            ExecuteSelectedTask();
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            StopSelectedTask();
        }

        // ==================== 业务逻辑方法 ====================

        /*******************************************************************************
        * 函数名称：CreateNewTask
        * 函数描述：创建新任务，动态添加到任务列表
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void CreateNewTask()
        {
            // 检查是否已达到最大任务数
            if (_tasks.Count >= 4)
            {
                MessageBox.Show("已达到最大任务数量(4个)，请先执行或删除现有任务", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AI 2026-03-11: 先保存当前任务的状态
            SaveCurrentTaskFromUI();

            // 创建新任务
            var task = new TaskInfo
            {
                Name = $"新任务 {_tasks.Count + 1}",
                Description = string.Empty,
                RequirementId = string.Empty,
                Status = TaskAIStatus.Pending,
                CreatedTime = DateTime.Now,
                AgentName = GetDefaultTaskAgentName()
            };

            _tasks.Add(task);
            _taskCancellations.Add(null);

            // 更新任务列表显示
            RefreshTaskGrid();
            SelectTaskGridRow(_tasks.Count - 1);

            UpdateStatus($"已创建新任务，当前共 {_tasks.Count} 个任务");
        }

        /*******************************************************************************
        * 函数名称：ExecuteAllTasks
        * 函数描述：执行所有任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void ExecuteAllTasks()
        {
            SaveCurrentTaskFromUI();
            for (int i = 0; i < _tasks.Count; i++)
            {
                _ = ExecuteTaskAsync(i);
            }
            UpdateStatus("Running all tasks...");
        }

        /*******************************************************************************
        * 函数名称：StopAllTasks
        * 函数描述：停止所有任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void StopAllTasks()
        {
            for (int i = 0; i < _tasks.Count; i++)
            {
                CancelTask(i);
            }
            UpdateStatus("Stopped all tasks");
        }

        /*******************************************************************************
        * 函数名称：RefreshAll
        * 函数描述：刷新所有状态
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void RefreshAll()
        {
            UpdateStatus("正在检测连接状态...");
            _ = RefreshAllAsync();
        }

        private async Task RefreshAllAsync()
        {
            try
            {
                await LoadUserSettingsAsync(showErrors: true);
                await UpdateConnectionStatusAsync();
                await LoadTasksFromConfiguredSourceAsync(showMessageOnEmpty: true, showErrors: true);
                UpdateStatus("刷新完成");
            }
            catch (Exception ex)
            {
                UpdateStatus($"刷新失败: {ex.Message}");
            }
        }

        /*******************************************************************************
        * 函数名称：ShowAgentSettings
        * 函数描述：显示Agent配置对话框
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void ShowAgentSettings()
        {
            if (_app == null)
            {
                MessageBox.Show("系统未初始化", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var agentConfig = LoadAgentConfiguration();
                using (var dialog = new AgentSettingsDialog(agentConfig))
                {
                    dialog.ShowDialog();

                    if (dialog.ConfigurationChanged)
                    {
                        var newConfig = LoadAgentConfiguration();
                        if (newConfig != null)
                        {
                            _app.AgentManager.LoadFromConfiguration(newConfig);
                            UpdateAgentComboBoxes();
                            connectionStatus.Text = "Agent配置已更新";
                            UpdateStatus("Agent配置已更新");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开Agent配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*******************************************************************************
        * 函数名称：LoadAgentConfiguration
        * 函数描述：从配置文件加载Agent配置
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：AgentConfiguration? - Agent配置对象
        ******************************************************************************/
        private AgentConfiguration? LoadAgentConfiguration()
        {
            return ConfigurationStore.Load()?.AgentConfig;
        }

        /*******************************************************************************
        * 函数名称：ShowAbout
        * 函数描述：显示关于对话框
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void ShowAbout()
        {
            MessageBox.Show(
                "CDMClaw - 柜台极速AI助手系统 V1.0\n\n" +
                "Copyright (C) 2023-2028\n" +
                "SHENZHEN KINGDOM Co., Ltd.\n\n" +
                "主窗体，提供任务管理和AI交互功能的用户界面",
                "关于",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /*******************************************************************************
        * 函数名称：StartPipelineForTask
        * 函数描述：为指定任务启动管道交互
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           index - 任务索引
        * 返回结果：Task - 异步任务
        *******************************************************************************/
        private async Task StartPipelineForTask(int index)
        {
            if (_tasks.Count == 0 || index < 0 || index >= _tasks.Count) return;
            if (_app == null) return;

            var task = _tasks[index];

            // AI 2026-03-11: 通过CreateAgent接口创建Agent实例
            var agent = _app.AgentManager.GetAgent(task.AgentName);
            if (agent == null)
            {
                AppendLog(task, $"未找到Agent: {task.AgentName}");
                // AI 2026-03-11: 在resultConsole中显示提示信息
                RunOnUi(() =>
                {
                    if (index == _selectedTaskIndex)
                    {
                        resultConsole.WriteText($"注意: 未找到Agent [{task.AgentName}]，请先在Agent配置中添加该Agent。" + Environment.NewLine);
                        AppendLog(task, $"注意: 未找到Agent [{task.AgentName}]，请先在Agent配置中添加该Agent。" + Environment.NewLine);
                    }
                });
                return;
            }

            // AI 2026-03-11: 清理旧的管道管理器
            if (_pipelineManagers.TryGetValue(index, out var oldPipeline))
            {
                try
                {
                    oldPipeline.Dispose();
                }
                catch { }
                _pipelineManagers.Remove(index);
            }

            try
            {
                // AI 2026-03-11: 使用CreateAgent接口创建Agent并执行查询
                string taskDetails = BuildTaskDetailsContext(index);
                string fullQuery = $"{taskDetails}\n用户请求: {task.Description}";

                // AI 2026-03-11: 使用带回调的方法处理请求,实现实时输出展示
                var response = await Task.Run(async () =>
                {
                    return await _app.ProcessQueryWithCallbackAsync(
                        fullQuery,
                        task.AgentName,
                        onProgress: (chunk) =>
                        {
                            // AI 2026-03-11: 实时将Agent的管道输出显示到结果窗口
                            RunOnUi(() =>
                            {
                                if (index == _selectedTaskIndex)
                                {
                                    resultConsole.WriteText(chunk);
                                    AppendLog(task, chunk);
                                }
                            });
                        },
                        sendToWeWork: false);
                });

                // AI 2026-03-11: 将结果显示到resultConsole
                if (!string.IsNullOrEmpty(response))
                {
                    AppendLog(task, "管道交互完成");
                }
                else
                {
                    AppendLog(task, "管道交互未获得响应");
                }
            }
            catch (Exception ex)
            {
                AppendLog(task, $"启动管道失败: {ex.Message}");
                // AI 2026-03-11: 在resultConsole中显示错误信息
                RunOnUi(() =>
                {
                    if (index == _selectedTaskIndex)
                    {
                        //resultConsole.WriteText($"管道启动失败: {ex.Message}" + Environment.NewLine);
                        AppendLog(task, $"管道启动失败: {ex.Message}" + Environment.NewLine);
                    }
                });

                // AI 2026-03-11: 清理失败的管道
                if (_pipelineManagers.TryGetValue(index, out var pipeline))
                {
                    try
                    {
                        pipeline.Dispose();
                    }
                    catch { }
                    _pipelineManagers.Remove(index);
                }
            }
        }

        /*******************************************************************************
        * 函数名称：MainForm_FormClosing
        * 函数描述：窗体关闭事件处理
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        ******************************************************************************/
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // 停止所有任务
            StopAllTasks();

            // AI 2026-03-11: 清理所有管道管理器
            foreach (var pipeline in _pipelineManagers.Values)
            {
                try
                {
                    pipeline.Dispose();
                }
                catch { }
            }
            _pipelineManagers.Clear();

            // AI 2026-03-11: 停止原生命令窗口
           // resultConsole.StopConsole();
        }

        /*******************************************************************************
        * 函数名称：BuildTaskDetailsContext
        * 函数描述：构建任务明细上下文(包含所有任务信息)
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           currentIndex - 当前任务索引
        * 返回结果：string - 任务明细上下文
        *******************************************************************************/
        private string BuildTaskDetailsContext(int currentIndex)
        {
            var context = new StringBuilder();

            context.AppendLine("=== 任务明细 ===");
            context.AppendLine($"当前时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            context.AppendLine($"任务总数: {_tasks.Count}");
            context.AppendLine();

            // AI 2026-03-11: 添加所有任务的摘要信息
            for (int i = 0; i < _tasks.Count; i++)
            {
                var t = _tasks[i];
                context.AppendLine($"任务 {i + 1}: {t.Name}");
                if (!string.IsNullOrWhiteSpace(t.RequirementId))
                {
                    context.AppendLine($"  需求ID: {t.RequirementId}");
                }
                if (!string.IsNullOrWhiteSpace(t.ProductId))
                {
                    context.AppendLine($"  产品ID: {t.ProductId}");
                }
                if (!string.IsNullOrWhiteSpace(t.DeveloperName))
                {
                    context.AppendLine($"  开发人员: {t.DeveloperName}");
                }
                if (!string.IsNullOrWhiteSpace(t.RequirementStatus))
                {
                    context.AppendLine($"  需求状态: {t.RequirementStatus}");
                }
                context.AppendLine($"  状态: {t.Status}");
                context.AppendLine($"  Agent: {t.AgentName}");
                if (i == currentIndex)
                {
                    context.AppendLine("  (当前任务)");
                    context.AppendLine($"  描述: {t.Description}");
                    if (!string.IsNullOrWhiteSpace(t.DetailText) &&
                        !string.Equals(t.DetailText, t.Description, StringComparison.Ordinal))
                    {
                        context.AppendLine($"  详情: {t.DetailText}");
                    }
                }
                else if (!string.IsNullOrEmpty(t.Description))
                {
                    context.AppendLine($"  描述: {t.Description}");
                    if (!string.IsNullOrWhiteSpace(t.DetailText) &&
                        !string.Equals(t.DetailText, t.Description, StringComparison.Ordinal))
                    {
                        context.AppendLine($"  详情: {t.DetailText}");
                    }
                }
                context.AppendLine();
            }

            return context.ToString();
        }

        /*******************************************************************************
        * 函数名称：ShowTestAgentDialog
        * 函数描述：显示测试Agent对话框
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void ShowTestAgentDialog()
        {
            if (_app == null)
            {
                MessageBox.Show("系统未初始化", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // AI 2026-03-11: 从配置中获取Codebuddy CLI路径
                string codebuddyPath = string.Empty;
                var agent = _app.AgentManager.GetAgent("CodebuddyCLI");
                if (agent != null && agent is CodebuddyCliAgent cliAgent)
                {
                    // 从GetModelInfo中解析路径
                    var modelInfo = cliAgent.GetModelInfo();
                    var pathPart = modelInfo.Split(new[] { "Path: " }, StringSplitOptions.None);
                    if (pathPart.Length > 1)
                    {
                        codebuddyPath = pathPart[1].Split(',')[0];
                    }
                }

                if (string.IsNullOrEmpty(codebuddyPath))
                {
                    MessageBox.Show("未找到Codebuddy CLI配置，请在Agent设置中配置CodebuddyCLI", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var dialog = new TestAgentDialog(codebuddyPath))
                {
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开Agent测试对话框失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

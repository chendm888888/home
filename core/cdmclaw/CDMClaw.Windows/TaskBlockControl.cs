/******************************************************************************
*
*                            个人AI助手系统(CDMClaw) V1.0
*
*           Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.
*
*                             All Rights Reserved.
*
* ===========================================================================
*
* 文 件 名：TaskBlockControl.cs
* 模块名称：任务块控件
* 功能说明：单个任务块的显示和控制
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
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CDMClaw.Core;
using CDMClaw.Core.AI;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 任务块控件 - 用于显示和控制单个任务
    /// </summary>
    public partial class TaskBlockControl : UserControl
    {
        private TaskInfo? _task;
        private CancellationTokenSource? _cancellationTokenSource;
        private CDMClawApp? _app;

        public event EventHandler? TaskStatusChanged;

        public TaskInfo? Task
        {
            get => _task;
            set
            {
                _task = value;
                UpdateDisplay();
            }
        }

        public CDMClawApp? App
        {
            get => _app;
            set => _app = value;
        }

        /*******************************************************************************
        * 函数名称：UpdateAgentList
        * 函数描述：更新Agent下拉列表
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           agents - Agent列表
        * 返回结果：void
        *******************************************************************************/
        public void UpdateAgentList(System.Collections.Generic.IEnumerable<IAIAgent> agents)
        {
            taskAgentComboBox.Items.Clear();
            foreach (var agent in agents)
            {
                taskAgentComboBox.Items.Add(agent.Name);
            }

            if (taskAgentComboBox.Items.Count > 0)
            {
                taskAgentComboBox.SelectedIndex = 0;
            }
        }

        /*******************************************************************************
        * 函数名称：Execute
        * 函数描述：执行任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        public void Execute()
        {
            ExecuteButton_Click(this, EventArgs.Empty);
        }

        /*******************************************************************************
        * 函数名称：Stop
        * 函数描述：停止任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        public void Stop()
        {
            StopButton_Click(this, EventArgs.Empty);
        }

        public TaskBlockControl()
        {
            InitializeComponent();
            InitializeTask();
        }

        public TaskBlockControl(TaskInfo task, CDMClawApp? app) : this()
        {
            _task = task;
            _app = app;
            UpdateDisplay();
        }

        /*******************************************************************************
        * 函数名称：InitializeTask
        * 函数描述：初始化任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void InitializeTask()
        {
            // 创建默认任务
            _task = new TaskInfo
            {
                Name = "新任务",
                Description = "请输入任务描述",
                Status = CDMClaw.Core.TaskAIStatus.Pending,
                CreatedTime = DateTime.Now,
                AgentName = "CDMClaw"
            };
        }

        /*******************************************************************************
        * 函数名称：UpdateDisplay
        * 函数描述：更新显示
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void UpdateDisplay()
        {
            if (_task == null) return;

            taskNameTextBox.Text = _task.Name;
            taskAgentComboBox.Text = _task.AgentName;
            taskDescriptionTextBox.Text = _task.Description;

            // 更新状态显示
            UpdateStatusDisplay();
        }

        /*******************************************************************************
        * 函数名称：UpdateStatusDisplay
        * 函数描述：更新状态显示
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void UpdateStatusDisplay()
        {
            if (_task == null) return;

            switch (_task.Status)
            {
                case CDMClaw.Core.TaskAIStatus.Pending:
                    statusLabel.Text = "待执行";
                    statusLabel.ForeColor = Color.Gray;
                    executeButton.Enabled = true;
                    stopButton.Enabled = false;
                    progressBar.Style = ProgressBarStyle.Blocks;
                    progressBar.Value = 0;
                    break;
                case CDMClaw.Core.TaskAIStatus.Running:
                    statusLabel.Text = "执行中";
                    statusLabel.ForeColor = Color.Blue;
                    executeButton.Enabled = false;
                    stopButton.Enabled = true;
                    progressBar.Style = ProgressBarStyle.Marquee;
                    break;
                case CDMClaw.Core.TaskAIStatus.Completed:
                    statusLabel.Text = "已完成";
                    statusLabel.ForeColor = Color.Green;
                    executeButton.Enabled = true;
                    stopButton.Enabled = false;
                    progressBar.Style = ProgressBarStyle.Blocks;
                    progressBar.Value = 100;
                    break;
                case CDMClaw.Core.TaskAIStatus.Cancelled:
                    statusLabel.Text = "已取消";
                    statusLabel.ForeColor = Color.Orange;
                    executeButton.Enabled = true;
                    stopButton.Enabled = false;
                    progressBar.Style = ProgressBarStyle.Blocks;
                    progressBar.Value = 0;
                    break;
                case CDMClaw.Core.TaskAIStatus.Failed:
                    statusLabel.Text = "失败";
                    statusLabel.ForeColor = Color.Red;
                    executeButton.Enabled = true;
                    stopButton.Enabled = false;
                    progressBar.Style = ProgressBarStyle.Blocks;
                    progressBar.Value = 0;
                    break;
            }
        }

        /*******************************************************************************
        * 函数名称：AppendLog
        * 函数描述：追加日志
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           message - 日志消息
        * 返回结果：void
        *******************************************************************************/
        private void AppendLog(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            logTextBox.AppendText($"[{timestamp}] {message}\n");
            logTextBox.ScrollToCaret();
        }

        /*******************************************************************************
        * 函数名称：ExecuteButton_Click
        * 函数描述：执行按钮点击事件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void ExecuteButton_Click(object sender, EventArgs e)
        {
            if (_task == null || _app == null) return;

            if (_task.Status == CDMClaw.Core.TaskAIStatus.Running) return;

            // 在后台线程执行任务
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                await ExecuteTaskInBackground();
            });
        }

        /*******************************************************************************
        * 函数名称：ExecuteTaskInBackground
        * 函数描述：在后台线程执行任务
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task - 异步任务
        *******************************************************************************/
        private async Task ExecuteTaskInBackground()
        {
            try
            {
                // 更新任务信息
                if (InvokeRequired)
                {
                    Invoke(() =>
                    {
                        _cancellationTokenSource = new CancellationTokenSource();
                        _task!.Description = taskDescriptionTextBox.Text;
                        _task!.AgentName = taskAgentComboBox.Text;
                        _task!.Status = CDMClaw.Core.TaskAIStatus.Running;
                        _task!.Logs.Clear();
                        UpdateStatusDisplay();

                        AppendLog($"开始执行任务: {_task!.Name}");
                        AppendLog($"使用 Agent: {_task!.AgentName}");
                    });
                }
                else
                {
                    _cancellationTokenSource = new CancellationTokenSource();
                    _task!.Description = taskDescriptionTextBox.Text;
                    _task!.AgentName = taskAgentComboBox.Text;
                    _task!.Status = CDMClaw.Core.TaskAIStatus.Running;
                    _task!.Logs.Clear();
                    UpdateStatusDisplay();

                    AppendLog($"开始执行任务: {_task!.Name}");
                    AppendLog($"使用 Agent: {_task!.AgentName}");
                }

                // 使用CDMClaw处理任务
                string result;
                if (string.IsNullOrEmpty(_task!.AgentName))
                {
                    result = await _app.ProcessQueryAsync(_task!.Description);
                }
                else
                {
                    result = await _app.ProcessQueryAsync(_task!.Description, _task!.AgentName);
                }

                // 更新执行结果
                if (InvokeRequired)
                {
                    Invoke(() =>
                    {
                        _task!.Result = result;
                        _task!.Status = CDMClaw.Core.TaskAIStatus.Completed;
                        _task!.Logs.Add($"任务执行完成");

                        resultTextBox.Text = result;
                        AppendLog("任务执行完成");
                        UpdateStatusDisplay();

                        TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                    });
                }
                else
                {
                    _task!.Result = result;
                    _task!.Status = TaskAIStatus.Completed;
                    _task!.Logs.Add($"任务执行完成");

                    resultTextBox.Text = result;
                    AppendLog("任务执行完成");
                    UpdateStatusDisplay();

                    TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (OperationCanceledException)
            {
                if (InvokeRequired)
                {
                    Invoke(() =>
                    {
                        _task!.Status = CDMClaw.Core.TaskAIStatus.Cancelled;
                        _task!.Logs.Add("任务已取消");
                        AppendLog("任务已取消");
                        UpdateStatusDisplay();

                        TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                    });
                }
                else
                {
                    _task!.Status = CDMClaw.Core.TaskAIStatus.Cancelled;
                    _task!.Logs.Add("任务已取消");
                    AppendLog("任务已取消");
                    UpdateStatusDisplay();

                    TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                if (InvokeRequired)
                {
                    Invoke(() =>
                    {
                        _task!.Status = CDMClaw.Core.TaskAIStatus.Failed;
                        _task!.Logs.Add($"执行失败: {ex.Message}");
                        AppendLog($"执行失败: {ex.Message}");
                        UpdateStatusDisplay();

                        TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                    });
                }
                else
                {
                    _task!.Status = CDMClaw.Core.TaskAIStatus.Failed;
                    _task!.Logs.Add($"执行失败: {ex.Message}");
                    AppendLog($"执行失败: {ex.Message}");
                    UpdateStatusDisplay();

                    TaskStatusChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /*******************************************************************************
        * 函数名称：StopButton_Click
        * 函数描述：停止按钮点击事件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void StopButton_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            AppendLog("正在停止任务执行...");
        }

        /*******************************************************************************
        * 函数名称：EditButton_Click
        * 函数描述：编辑按钮点击事件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void EditButton_Click(object sender, EventArgs e)
        {
            if (_task == null) return;

            using (var dialog = new TaskDialog(_task, _app?.AgentManager))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _task.Name = dialog.Task.Name;
                    _task.Description = dialog.Task.Description;
                    _task.AgentName = dialog.Task.AgentName;
                    UpdateDisplay();
                }
            }
        }
    }
}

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
* 文 件 名：TaskDialog.cs
* 模块名称：任务对话框
* 功能说明：任务创建/编辑对话框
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
using System.Windows.Forms;
using CDMClaw.Core;
using CDMClaw.Core.AI;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 任务编辑对话框
    /// </summary>
    public partial class TaskDialog : Form
    {
        public TaskInfo Task { get; private set; }
        private readonly AgentManager? _agentManager;

        /*******************************************************************************
        * 函数名称：TaskDialog
        * 函数描述：构造函数
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           task - 任务信息
        *           agentManager - Agent管理器
        * 返回结果：无
        *******************************************************************************/
        public TaskDialog(TaskInfo task, AgentManager? agentManager = null)
        {
            InitializeComponent();
            Task = task;
            _agentManager = agentManager;
        }

        /*******************************************************************************
        * 函数名称：TaskDialog_Load
        * 函数描述：窗体加载事件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void TaskDialog_Load(object? sender, EventArgs e)
        {
            // 加载任务信息
            txtName.Text = Task.Name;
            txtDescription.Text = Task.Description;

            // 加载Agent列表
            if (_agentManager != null)
            {
                foreach (var agent in _agentManager.GetAllAgents())
                {
                    cmbAgent.Items.Add(agent.Name);
                }

                if (!string.IsNullOrEmpty(Task.AgentName) && cmbAgent.Items.Contains(Task.AgentName))
                {
                    cmbAgent.SelectedItem = Task.AgentName;
                }
                else if (cmbAgent.Items.Count > 0)
                {
                    cmbAgent.SelectedIndex = 0;
                }
            }
        }

        /*******************************************************************************
        * 函数名称：btnOK_Click
        * 函数描述：确定按钮点击事件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void btnOK_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入任务名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("请输入任务描述", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 更新任务信息
            Task.Name = txtName.Text.Trim();
            Task.Description = txtDescription.Text.Trim();
            Task.AgentName = cmbAgent.SelectedItem?.ToString() ?? string.Empty;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

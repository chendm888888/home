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
* 文 件 名：TaskBarControl.cs
* 模块名称：任务栏控件
* 功能说明：左侧任务栏，动态展示已录入的任务
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：2.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-11    AI Assistant     初试版本
* 2026-03-11    AI Assistant     改为动态显示任务列表
*
******************************************************************************/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CDMClaw.Core;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 任务栏控件 - 左侧动态任务选择器
    /// </summary>
    public partial class TaskBarControl : UserControl
    {
        private int _selectedTaskIndex = -1;
        private readonly List<Panel> _taskPanels = new List<Panel>();
        private readonly List<Label> _taskLabels = new List<Label>();
        private int _taskCount = 0;

        public event EventHandler? TaskSelected;

        public int SelectedTaskIndex => _selectedTaskIndex;

        /// <summary>
        /// 当前显示的任务数量
        /// </summary>
        public int VisibleTaskCount => _taskCount;

        public TaskBarControl()
        {
            InitializeComponent();
            InitializeTaskBlocks();
        }

        /*******************************************************************************
        * 函数名称：InitializeTaskBlocks
        * 函数描述：初始化任务块列表
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void InitializeTaskBlocks()
        {
            _taskPanels.Add(taskBlock1Panel);
            _taskPanels.Add(taskBlock2Panel);
            _taskPanels.Add(taskBlock3Panel);
            _taskPanels.Add(taskBlock4Panel);

            _taskLabels.Add(taskBlock1Label);
            _taskLabels.Add(taskBlock2Label);
            _taskLabels.Add(taskBlock3Label);
            _taskLabels.Add(taskBlock4Label);

            // 默认隐藏所有任务块
            foreach (var panel in _taskPanels)
            {
                panel.Visible = false;
            }

            _taskCount = 0;
        }

        /*******************************************************************************
        * 函数名称：SetTaskCount
        * 函数描述：设置显示的任务数量
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           count - 任务数量
        * 返回结果：void
        *******************************************************************************/
        public void SetTaskCount(int count)
        {
            int oldCount = _taskCount;
            _taskCount = Math.Min(count, 4);

            for (int i = 0; i < _taskPanels.Count; i++)
            {
                _taskPanels[i].Visible = (i < _taskCount);
            }

            // AI 2026-03-11: 仅在任务数量变化或选中索引无效时才重新选择任务
            // 避免在初始化时触发不必要的事件
            if (_selectedTaskIndex >= _taskCount || _selectedTaskIndex < 0)
            {
                if (_taskCount > 0)
                {
                    // AI 2026-03-11: 如果是因为任务数量增加(从0变为1),选择新添加的任务
                    if (oldCount == 0 && _taskCount > 0)
                    {
                        SelectTask(_taskCount - 1);
                    }
                    else
                    {
                        SelectTask(0);
                    }
                }
                else
                {
                    _selectedTaskIndex = -1;
                }
            }
        }

        /*******************************************************************************
        * 函数名称：SelectTask
        * 函数描述：选择任务
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           index - 任务索引
        * 返回结果：void
        ******************************************************************************/
        public void SelectTask(int index)
        {
            if (index < 0 || index >= _taskCount) return;

            _selectedTaskIndex = index;
            UpdateTaskSelection();
            TaskSelected?.Invoke(this, EventArgs.Empty);
        }

        /*******************************************************************************
        * 函数名称：UpdateTaskSelection
        * 函数描述：更新任务选择状态
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        private void UpdateTaskSelection()
        {
            for (int i = 0; i < _taskPanels.Count; i++)
            {
                if (_taskPanels[i].Visible)
                {
                    _taskPanels[i].BackColor = (i == _selectedTaskIndex) ? Color.FromArgb(51, 153, 255) : Color.White;
                    _taskLabels[i].ForeColor = (i == _selectedTaskIndex) ? Color.White : Color.Black;
                }
            }
        }

        /*******************************************************************************
        * 函数名称：UpdateTaskName
        * 函数描述：更新任务名称
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           index - 任务索引
        *           name - 任务名称
        * 返回结果：void
        ******************************************************************************/
        public void UpdateTaskName(int index, string name)
        {
            if (index < 0 || index >= _taskLabels.Count) return;

            _taskLabels[index].Text = string.IsNullOrEmpty(name) ? $"任务 {index + 1}" : $"任务 {index + 1}: {name}";
        }

        /*******************************************************************************
        * 函数名称：ClearAllTasks
        * 函数描述：清除所有任务显示
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        public void ClearAllTasks()
        {
            foreach (var panel in _taskPanels)
            {
                panel.Visible = false;
            }
            _taskCount = 0;
            _selectedTaskIndex = -1;
        }

        private void taskBlock1Panel_Click(object sender, EventArgs e)
        {
            SelectTask(0);
        }

        private void taskBlock2Panel_Click(object sender, EventArgs e)
        {
            SelectTask(1);
        }

        private void taskBlock3Panel_Click(object sender, EventArgs e)
        {
            SelectTask(2);
        }

        private void taskBlock4Panel_Click(object sender, EventArgs e)
        {
            SelectTask(3);
        }

        // AI 2026-03-11: 标签点击事件 - 将点击事件传递到父Panel
        private void taskBlockLabel_Click(object sender, EventArgs e)
        {
            if (sender is Label label && label.Parent is Panel panel)
            {
                int index = _taskPanels.IndexOf(panel);
                if (index >= 0)
                {
                    SelectTask(index);
                }
            }
        }
    }
}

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
* 文 件 名：ConsoleControl.cs
* 模块名称：控制台控件
* 功能说明：嵌入原生命令窗口的控件
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：1.1
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-11    AI Assistant     初试版本
* 2026-03-11    AI Assistant     改进输出方式，使用SendKeys模拟键盘输入
*
******************************************************************************/

using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CDMClaw.Windows
{
    /// <summary>
    /// 控制台控件 - 嵌入原生命令窗口
    /// </summary>
    public partial class ConsoleControl : UserControl
    {
        private RichTextBox _textBox;

        public event EventHandler? ConsoleStarted;
        public event EventHandler? ConsoleStopped;

        public bool IsConsoleRunning => true; // Always true since no process

        public ConsoleControl()
        {
            // Initialize RichTextBox
            _textBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(_textBox);
            this.BackColor = Color.Black;
        }

        /*******************************************************************************
        * 函数名称：StartConsole
        * 函数描述：启动并嵌入控制台窗口
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：bool - 是否成功启动
        ******************************************************************************/
        public bool StartConsole()
        {
            // No process needed, always return true
            ConsoleStarted?.Invoke(this, EventArgs.Empty);
            return true;
        }

        /*******************************************************************************
        * 函数名称：StopConsole
        * 函数描述：停止并关闭控制台窗口
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        public void StopConsole()
        {
            // No process to stop
            ConsoleStopped?.Invoke(this, EventArgs.Empty);
        }

        /*******************************************************************************
        * 函数名称：ClearConsole
        * 函数描述：清空控制台内容
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        ******************************************************************************/
        public void ClearConsole()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(ClearConsole));
            }
            else
            {
                _textBox.Clear();
            }
        }

        /*******************************************************************************
        * 函数名称：WriteLine
        * 函数描述：向控制台写入一行文本
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           text - 要写入的文本
        * 返回结果：void
        ******************************************************************************/
        public void WriteLine(string text)
        {
            WriteText(text + Environment.NewLine);
        }

        /*******************************************************************************
        * 函数名称：WriteText
        * 函数描述：直接向控制台发送文本（用于多行文本输出）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           text - 要写入的文本
        * 返回结果：void
        ******************************************************************************/
        public void WriteText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => WriteText(text)));
            }
            else
            {
                _textBox.AppendText(text);
                _textBox.ScrollToCaret();
            }
        }

    }
}

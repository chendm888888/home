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
* 文 件 名：TestAgentDialog.cs
* 模块名称：Agent测试对话框
* 功能说明：提供Agent测试界面，支持通过cmd管道调用codebuddy cli
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：1.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-11    AI Assistant     初试版本
*
******************************************************************************/

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CDMClaw.Windows
{
    /*******************************************************************************
    * 函数名称：Win32API
    * 函数描述：Windows API 声明
    * 开发人员：AI Assistant
    * 创建日期：2026-03-12
    *******************************************************************************/
    internal static class Win32API
    {
        // AI 2026-03-12: 查找窗口
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        // AI 2026-03-12: 获取窗口句柄
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // AI 2026-03-12: 设置前台窗口
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        // AI 2026-03-12: 发送键盘消息
        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, uint dwExtraInfo);

        // AI 2026-03-12: 获取窗口标题
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        // AI 2026-03-12: 获取当前前台窗口
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetForegroundWindow();

        // AI 2026-03-12: 获取具有焦点的窗口
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetFocus();

        // AI 2026-03-12: 将输入焦点设置到指定窗口
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetFocus(IntPtr hWnd);

        // AI 2026-03-12: 附加线程输入
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        // AI 2026-03-12: 获取窗口线程ID
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

        // AI 2026-03-12: 显示窗口
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        // AI 2026-03-12: 激活窗口
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetActiveWindow(IntPtr hWnd);

        // AI 2026-03-12: 虚拟键码
        public const int VK_RETURN = 0x0D;
        public const int KEYEVENTF_KEYUP = 0x0002;
        public const int KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const int SW_RESTORE = 9;
    }
    /// <summary>
    /// Agent测试对话框
    /// </summary>
    public partial class TestAgentDialog : Form
    {
        private readonly string _executablePath;

        /*******************************************************************************
        * 函数名称：TestAgentDialog
        * 函数描述：构造函数
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：
        *           executablePath - Codebuddy CLI 可执行文件路径
        * 返回结果：无
        *******************************************************************************/
        public TestAgentDialog(string executablePath)
        {
            _executablePath = executablePath;
            InitializeComponent();
            LoadAgentTypes();
            initProcess();
        }

        /*******************************************************************************
        * 函数名称：LoadAgentTypes
        * 函数描述：加载Agent类型到下拉框
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void LoadAgentTypes()
        {
            agentTypeComboBox.Items.Clear();
            agentTypeComboBox.Items.Add("CodebuddyCLI");
            agentTypeComboBox.Items.Add("QoderCLI");
            agentTypeComboBox.Items.Add("Claude");
            agentTypeComboBox.Items.Add("OpenAI");
            agentTypeComboBox.Items.Add("Local");

            if (agentTypeComboBox.Items.Count > 0)
            {
                agentTypeComboBox.SelectedIndex = 0;
            }
        }

        /*******************************************************************************
        * 函数名称：executeButton_Click
        * 函数描述：执行按钮点击事件处理
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private async void executeButton_Click(object sender, EventArgs e)
        {
            string agentType = agentTypeComboBox.Text;
            string content = contentTextBox.Text.Trim();

            if (string.IsNullOrEmpty(content))
            {
                MessageBox.Show("请输入要执行的内容", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            executeButton.Enabled = false;

            try
            {
                if(!isRule2AI)
                {
                    string contentRule = "每次结束后需要增加一个特定的输出标记：======ENDLINE======";

                    await ExecuteCodebuddyCliAsync(contentRule);
                    isRule2AI = true;
                }

                await ExecuteCodebuddyCliAsync(content);
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"执行错误: {ex.Message}{Environment.NewLine}");
            }
            finally
            {
                executeButton.Enabled = true;
            }
        }

        Process? process = null;
        private bool isRule2AI = false;
        private AutoResetEvent _outputAvailableEvent = new AutoResetEvent(false); // AI 2026-03-12: 输出可用信号
        private Thread? _outputReaderThread; // AI 2026-03-12: 输出读取线程
        private bool _isRunning = false; // AI 2026-03-12: 进程是否在运行
        private IntPtr _mainWindowHandle = IntPtr.Zero; // AI 2026-03-12: 进程主窗口句柄

        private void initProcess()
        {
            try
            {
                // AI 2026-03-12: 创建进程信息 - 打开 CMD 窗口（不重定向IO）
                var processStartInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/k",
                    UseShellExecute = false,
                    CreateNoWindow = false,  // AI 2026-03-12: 显示窗口
                    WindowStyle = ProcessWindowStyle.Normal
                };

                process = new Process { StartInfo = processStartInfo };
                process.Start();

                // AI 2026-03-12: 等待CMD窗口启动
                System.Threading.Thread.Sleep(1000);

                // AI 2026-03-12: 获取CMD窗口句柄
                _mainWindowHandle = FindCmdWindow();

                _isRunning = true;

                // AI 2026-03-12: 模拟粘贴输入 codebuddy cli 启动命令
                SimulatePasteAndEnter($"{_executablePath} cli");

                outputTextBox.AppendText($"CMD进程已启动 (PID: {process.Id}){Environment.NewLine}");
                outputTextBox.AppendText($"窗口句柄: 0x{_mainWindowHandle.ToString("X")}{Environment.NewLine}");
                outputTextBox.AppendText($"已自动启动: codebuddy cli{Environment.NewLine}");
                outputTextBox.AppendText($"提示: 后续通过模拟粘贴方式交互{Environment.NewLine}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"进程初始化失败: {ex.Message}{Environment.NewLine}");
                outputTextBox.AppendText($"可执行文件路径: {_executablePath}{Environment.NewLine}");
                _isRunning = false;
            }
        }

        /*******************************************************************************
        * 函数名称：FindCmdWindow
        * 函数描述：查找 CMD 窗口句柄
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        *
        * 参数说明：无
        * 返回结果：IntPtr - 窗口句柄
        *******************************************************************************/
        private IntPtr FindCmdWindow()
        {
            // AI 2026-03-12: 查找最新的控制台窗口
            IntPtr hwnd = Win32API.FindWindow("ConsoleWindowClass", null);

            if (hwnd != IntPtr.Zero && process != null)
            {
                // 验证窗口是否属于我们的进程
                Win32API.GetWindowThreadProcessId(hwnd, out uint processId);
                if (processId == process.Id)
                {
                    return hwnd;
                }
            }

            return IntPtr.Zero;
        }

        /*******************************************************************************
        * 函数名称：FindCodebuddyWindow
        * 函数描述：查找 CodeBuddy 窗口句柄
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        *
        * 参数说明：无
        * 返回结果：IntPtr - 窗口句柄
        *******************************************************************************/
        private IntPtr FindCodebuddyWindow()
        {
            // AI 2026-03-12: 尝试查找控制台窗口
            IntPtr hwnd = Win32API.FindWindow("ConsoleWindowClass", null);

            if (hwnd != IntPtr.Zero)
            {
                // 验证窗口是否属于我们的进程
                Win32API.GetWindowThreadProcessId(hwnd, out uint processId);
                if (processId == process.Id)
                {
                    return hwnd;
                }
            }

            return IntPtr.Zero;
        }

        /*******************************************************************************
        * 函数名称：StartOutputReader
        * 函数描述：启动后台输出读取线程（通过剪贴板）
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        * 修改日期：2026-03-12
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void StartOutputReader()
        {
            _outputReaderThread = new Thread(() =>
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("输出读取线程已启动");

                    // AI 2026-03-12: 由于没有重定向IO，无法直接读取输出
                    // 进程保持运行，等待通过UI Automation或其他方式读取
                    while (_isRunning && process != null && !process.HasExited)
                    {
                        System.Threading.Thread.Sleep(500);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"输出读取线程异常: {ex.Message}");
                }
            });

            _outputReaderThread.IsBackground = true;
            _outputReaderThread.Start();
        }

        /*******************************************************************************
        * 函数名称：SimulatePasteAndEnter
        * 函数描述：模拟粘贴和回车操作
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        * 修改日期：2026-03-12
        *
        * 参数说明：
        *           text - 要粘贴的文本
        * 返回结果：void
        *******************************************************************************/
        private void SimulatePasteAndEnter(string text)
        {
            try
            {
                // AI 2026-03-12: 步骤1 - 获取并验证窗口句柄
                if (_mainWindowHandle == IntPtr.Zero)
                {
                    outputTextBox.AppendText($"警告: CMD窗口句柄为空，尝试重新查找...{Environment.NewLine}");
                    _mainWindowHandle = FindCmdWindow();
                }

                if (_mainWindowHandle == IntPtr.Zero)
                {
                    outputTextBox.AppendText($"错误: 无法找到CMD窗口句柄{Environment.NewLine}");
                    EnumerateConsoleWindows();
                    return;
                }

                outputTextBox.AppendText($"目标窗口句柄: 0x{_mainWindowHandle.ToString("X")}{Environment.NewLine}");

                // AI 2026-03-12: 步骤2 - 验证窗口是否有效
                uint targetThreadId = Win32API.GetWindowThreadProcessId(_mainWindowHandle, IntPtr.Zero);
                if (targetThreadId == 0)
                {
                    outputTextBox.AppendText($"错误: 无效的窗口句柄{Environment.NewLine}");
                    return;
                }

                outputTextBox.AppendText($"目标窗口线程ID: {targetThreadId}{Environment.NewLine}");

                // AI 2026-03-12: 步骤3 - 获取当前线程ID
                uint currentThreadId = Win32API.GetWindowThreadProcessId(Win32API.GetForegroundWindow(), IntPtr.Zero);
                outputTextBox.AppendText($"当前前台线程ID: {currentThreadId}{Environment.NewLine}");

                // AI 2026-03-12: 步骤4 - 确保窗口可见并激活
                Win32API.ShowWindow(_mainWindowHandle, Win32API.SW_RESTORE);
                System.Threading.Thread.Sleep(100);

                // AI 2026-03-12: 步骤5 - 强制设置为前台窗口
                Win32API.SetForegroundWindow(_mainWindowHandle);
                Win32API.SetActiveWindow(_mainWindowHandle);
                System.Threading.Thread.Sleep(200);

                // AI 2026-03-12: 步骤6 - 验证前台窗口是否正确
                IntPtr foregroundWindow = Win32API.GetForegroundWindow();
                outputTextBox.AppendText($"当前前台窗口: 0x{foregroundWindow.ToString("X")}{Environment.NewLine}");

                if (foregroundWindow != _mainWindowHandle)
                {
                    outputTextBox.AppendText($"警告: 前台窗口不匹配，尝试附加线程输入...{Environment.NewLine}");

                    // AI 2026-03-12: 附加线程输入以确保键盘事件发送到目标窗口
                    Win32API.AttachThreadInput(currentThreadId, targetThreadId, true);
                    Win32API.SetForegroundWindow(_mainWindowHandle);
                    System.Threading.Thread.Sleep(200);

                    foregroundWindow = Win32API.GetForegroundWindow();
                    outputTextBox.AppendText($"再次验证前台窗口: 0x{foregroundWindow.ToString("X")}{Environment.NewLine}");
                }

                // AI 2026-03-12: 步骤7 - 确保输入焦点在正确位置
                IntPtr focusWindow = Win32API.GetFocus();
                outputTextBox.AppendText($"当前焦点窗口: 0x{focusWindow.ToString("X")}{Environment.NewLine}");

                // AI 2026-03-12: 步骤8 - 将文本放入剪贴板
                Clipboard.Clear();
                Clipboard.SetText(text, TextDataFormat.UnicodeText);
                System.Threading.Thread.Sleep(100);

                outputTextBox.AppendText($"剪贴板内容已设置，长度: {text.Length}{Environment.NewLine}");

                // AI 2026-03-12: 步骤9 - 模拟 Ctrl+V 粘贴（使用keybd_event）
                Win32API.keybd_event(0x11, 0, 0, 0); // Ctrl down
                System.Threading.Thread.Sleep(20);
                Win32API.keybd_event(0x56, 0, 0, 0); // V down
                System.Threading.Thread.Sleep(20);
                Win32API.keybd_event(0x56, 0, Win32API.KEYEVENTF_KEYUP, 0); // V up
                System.Threading.Thread.Sleep(20);
                Win32API.keybd_event(0x11, 0, Win32API.KEYEVENTF_KEYUP, 0); // Ctrl up

                outputTextBox.AppendText($"粘贴操作已发送{Environment.NewLine}");

                // AI 2026-03-12: 步骤10 - 等待粘贴完成
                System.Threading.Thread.Sleep(300);

                // AI 2026-03-12: 步骤11 - 发送回车确认
                Win32API.keybd_event(Win32API.VK_RETURN, 0, 0, 0); // Enter down
                System.Threading.Thread.Sleep(50);
                Win32API.keybd_event(Win32API.VK_RETURN, 0, Win32API.KEYEVENTF_KEYUP, 0); // Enter up

                outputTextBox.AppendText($"回车操作已发送{Environment.NewLine}");

                // AI 2026-03-12: 步骤12 - 如果附加了线程输入，现在分离
                if (foregroundWindow != _mainWindowHandle)
                {
                    Win32API.AttachThreadInput(currentThreadId, targetThreadId, false);
                }

                System.Diagnostics.Debug.WriteLine($"已粘贴并发送: {text}");
                outputTextBox.AppendText($"已发送: {text}{Environment.NewLine}");
                outputTextBox.AppendText($"{'='} 操作完成 {'='}{Environment.NewLine}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"模拟粘贴操作失败: {ex.Message}{Environment.NewLine}");
                outputTextBox.AppendText($"堆栈: {ex.StackTrace}{Environment.NewLine}");
            }
        }

        /*******************************************************************************
        * 函数名称：EnumerateConsoleWindows
        * 函数描述：枚举所有控制台窗口（调试用）
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        private void EnumerateConsoleWindows()
        {
            try
            {
                IntPtr hwnd = IntPtr.Zero;
                int count = 0;

                while (count < 10)
                {
                    hwnd = Win32API.FindWindowEx(IntPtr.Zero, hwnd, "ConsoleWindowClass", null);
                    if (hwnd == IntPtr.Zero)
                        break;

                    Win32API.GetWindowThreadProcessId(hwnd, out uint processId);
                    string title = GetWindowText(hwnd);

                    outputTextBox.AppendText($"  窗口 {count + 1}: 句柄=0x{hwnd.ToString("X")}, PID={processId}, 标题=\"{title}\"{Environment.NewLine}");

                    count++;
                }
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"枚举窗口失败: {ex.Message}{Environment.NewLine}");
            }
        }

        /*******************************************************************************
        * 函数名称：GetWindowText
        * 函数描述：获取窗口标题
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        *
        * 参数说明：
        *           hwnd - 窗口句柄
        * 返回结果：string - 窗口标题
        *******************************************************************************/
        private string GetWindowText(IntPtr hwnd)
        {
            try
            {
                int length = Win32API.GetWindowTextLength(hwnd);
                if (length == 0)
                    return "";

                StringBuilder sb = new StringBuilder(length + 1);
                Win32API.GetWindowText(hwnd, sb, sb.Capacity);
                return sb.ToString();
            }
            catch
            {
                return "";
            }
        }

        /*******************************************************************************
        * 函数名称：SendKeysToProcess
        * 函数描述：向进程发送键盘输入
        * 开发人员：AI Assistant
        * 创建日期：2026-03-12
        *
        * 参数说明：
        *           text - 要发送的文本
        * 返回结果：void
        *******************************************************************************/
        private void SendKeysToProcess(string text)
        {
            try
            {
                if (_mainWindowHandle != IntPtr.Zero)
                {
                    // AI 2026-03-12: 设置为前台窗口
                    Win32API.SetForegroundWindow(_mainWindowHandle);
                    System.Threading.Thread.Sleep(100);

                    // AI 2026-03-12: 使用 Windows Forms SendKeys
                    SendKeys.SendWait(text);

                    // AI 2026-03-12: 发送回车
                    SendKeys.SendWait("{ENTER}");

                    System.Diagnostics.Debug.WriteLine($"已发送: {text}");
                }
                else
                {
                    outputTextBox.AppendText($"警告: 无法找到窗口句柄{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"发送键盘输入失败: {ex.Message}{Environment.NewLine}");
            }
        }
        /*******************************************************************************
        * 函数名称：ExecuteCodebuddyCliAsync
        * 函数描述：通过模拟粘贴与CodeBuddy CLI交互
        * 开发人员：AI Assistant
        * 修改日期：2026-03-12
        *
        * 参数说明：
        *           input - 输入内容
        * 返回结果：Task - 异步任务
        *******************************************************************************/
        private async Task ExecuteCodebuddyCliAsync(string input)
        {
            outputTextBox.AppendText($"执行命令: {input}{Environment.NewLine}");
            outputTextBox.AppendText($"{'='} 正在通过模拟粘贴发送... {'='}{Environment.NewLine}");

            try
            {
                // AI 2026-03-12: 检查进程状态
                if (process == null || process.HasExited || !_isRunning)
                {
                    outputTextBox.AppendText($"警告: 进程未运行或已退出，正在重新初始化...{Environment.NewLine}");
                    initProcess();
                    await Task.Delay(2000);
                }

                // AI 2026-03-12: 通过模拟粘贴发送输入
                SimulatePasteAndEnter(input);

                // AI 2026-03-12: 等待处理（给AI一些时间响应）
                await Task.Delay(2000);

                outputTextBox.AppendText($"{'='} 命令已发送 {'='}{Environment.NewLine}");
                outputTextBox.AppendText($"提示: 请在CMD窗口中查看输出结果{Environment.NewLine}");
                outputTextBox.AppendText($"提示: 进程保持运行{Environment.NewLine}");
                outputTextBox.AppendText($"进程PID: {process.Id}{Environment.NewLine}");
                outputTextBox.AppendText(Environment.NewLine);
            }
            catch (Exception ex)
            {
                outputTextBox.AppendText($"执行异常: {ex.Message}{Environment.NewLine}");
                outputTextBox.AppendText($"进程状态: {(process?.HasExited == true ? "已退出" : "运行中")}{Environment.NewLine}");
            }
        }

        /*******************************************************************************
        * 函数名称：TestAgentDialog_FormClosing
        * 函数描述：窗体关闭事件处理
        * 开发人员：AI Assistant
        * 修改日期：2026-03-12
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void TestAgentDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            // AI 2026-03-12: 清理资源
            try
            {
                _isRunning = false;

                // AI 2026-03-12: 停止输出读取线程
                if (_outputReaderThread != null && _outputReaderThread.IsAlive)
                {
                    _outputReaderThread.Join(1000);
                }

                // AI 2026-03-12: 清理长期运行的进程
                if (process != null && !process.HasExited)
                {
                    // 先尝试优雅退出
                    try
                    {
                        process.StandardInput.WriteLine("exit");
                        process.StandardInput.Flush();

                        // 等待进程退出（最多3秒）
                        if (!process.WaitForExit(3000))
                        {
                            // 强制终止
                            process.Kill();
                        }
                    }
                    catch { }
                }

                // AI 2026-03-12: 释放事件
                _outputAvailableEvent?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"清理资源时出错: {ex.Message}");
            }
            finally
            {
                process?.Dispose();
                process = null;
            }
        }

        /*******************************************************************************
        * 函数名称：closeButton_Click
        * 函数描述：关闭按钮点击事件处理
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /*******************************************************************************
        * 函数名称：clearButton_Click
        * 函数描述：清空按钮点击事件处理
        * 开发人员：AI Assistant
        * 创建日期：2026-03-11
        *
        * 参数说明：
        *           sender - 事件发送者
        *           e - 事件参数
        * 返回结果：void
        *******************************************************************************/
        private void clearButton_Click(object sender, EventArgs e)
        {
            outputTextBox.Clear();
            contentTextBox.Clear();
        }
    }
}

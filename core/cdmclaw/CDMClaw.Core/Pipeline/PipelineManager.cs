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
* 文 件 名：PipelineManager.cs
* 模块名称：管道交互管理器
* 功能说明：通过PowerShell管道与Codebuddy CLI进行多次交互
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
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CDMClaw.Core.Pipeline
{
    /// <summary>
    /// 管道交互管理器
    /// 通过PowerShell管道与Codebuddy CLI进行多次交互
    /// </summary>
    public class PipelineManager : IDisposable
    {
        private Process? _powerShellProcess;
        private readonly string _codebuddyPath;
        private readonly int _timeoutMs;
        private readonly StringBuilder _outputBuffer;
        private readonly object _outputLock = new object();
        private bool _isDisposed;
        private CancellationTokenSource? _cancellationTokenSource;

        /// <summary>
        /// 是否正在运行
        /// </summary>
        public bool IsRunning => _powerShellProcess != null && !_powerShellProcess.HasExited;

        /// <summary>
        /// 输出事件
        /// </summary>
        public event EventHandler<string>? OutputReceived;

        /// <summary>
        /// 错误事件
        /// </summary>
        public event EventHandler<string>? ErrorReceived;

        /*******************************************************************************
        * 函数名称：PipelineManager
        * 函数描述：构造函数
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           codebuddyPath - Codebuddy CLI路径
        *           timeoutMs - 超时时间(毫秒)，默认300000(5分钟)
        * 返回结果：无
        *******************************************************************************/
        public PipelineManager(string codebuddyPath, int timeoutMs = 300000)
        {
            _codebuddyPath = codebuddyPath ?? throw new ArgumentNullException(nameof(codebuddyPath));
            _timeoutMs = timeoutMs > 0 ? timeoutMs : 300000;
            _outputBuffer = new StringBuilder();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        /*******************************************************************************
        * 函数名称：StartAsync
        * 函数描述：启动PowerShell管道
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：无
        * 返回结果：Task<bool> - 是否成功启动
        *******************************************************************************/
        public async Task<bool> StartAsync()
        {
            try
            {
                if (IsRunning)
                {
                    return true;
                }

                // AI 2026-03-11: 不使用-NoExit参数，让PowerShell持续运行以支持交互
                _powerShellProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-NoLogo -NoProfile -Command \"\"",
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = false,
                        StandardInputEncoding = Encoding.UTF8,
                        StandardOutputEncoding = Encoding.UTF8,
                        StandardErrorEncoding = Encoding.UTF8
                    }
                };

                _powerShellProcess.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        lock (_outputLock)
                        {
                            _outputBuffer.AppendLine(e.Data);
                        }
                        OutputReceived?.Invoke(this, e.Data);
                    }
                };

                _powerShellProcess.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        ErrorReceived?.Invoke(this, e.Data);
                    }
                };

                // AI 2026-03-11: 进程退出事件
                _powerShellProcess.Exited += (sender, e) =>
                {
                    ErrorReceived?.Invoke(this, "PowerShell进程已退出");
                };

                _powerShellProcess.EnableRaisingEvents = true;
                _powerShellProcess.Start();
                _powerShellProcess.BeginOutputReadLine();
                _powerShellProcess.BeginErrorReadLine();

                // 等待PowerShell启动
                await Task.Delay(500);

                // 清空输出缓冲区
                lock (_outputLock)
                {
                    _outputBuffer.Clear();
                }

                // AI 2026-03-11: 发送欢迎信息
                await SendCommandAsync("Write-Host 'PowerShell管道已启动，可进行交互' -ForegroundColor Green", false);

                return true;
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"启动PowerShell失败: {ex.Message}");
                return false;
            }
        }

        /*******************************************************************************
        * 函数名称：StopAsync
        * 函数描述：停止PowerShell管道
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task - 异步任务
        *******************************************************************************/
        public async Task StopAsync()
        {
            try
            {
                if (_powerShellProcess != null && !_powerShellProcess.HasExited)
                {
                    try
                    {
                        // AI 2026-03-11: 发送exit命令优雅退出
                        await SendCommandAsync("exit", false);
                    }
                    catch { }

                    // 等待进程退出
                    if (!_powerShellProcess.WaitForExit(2000))
                    {
                        _powerShellProcess.Kill(true);
                    }

                    _powerShellProcess.Dispose();
                    _powerShellProcess = null;
                }

                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = new CancellationTokenSource();

                lock (_outputLock)
                {
                    _outputBuffer.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"停止PowerShell失败: {ex.Message}");
            }
        }

        /*******************************************************************************
        * 函数名称：SendCommandAsync
        * 函数描述：向PowerShell发送命令
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           command - 命令内容
        *           waitForResponse - 是否等待响应，默认true
        * 返回结果：Task<string?> - 命令输出结果
        *******************************************************************************/
        public async Task<string?> SendCommandAsync(string command, bool waitForResponse = true)
        {
            if (_powerShellProcess == null || _powerShellProcess.HasExited)
            {
                throw new InvalidOperationException("PowerShell进程未运行");
            }

            if (_cancellationTokenSource?.Token.IsCancellationRequested == true)
            {
                throw new OperationCanceledException("操作已取消");
            }

            try
            {
                // AI 2026-03-11: 清空之前的输出缓冲区
                lock (_outputLock)
                {
                    _outputBuffer.Clear();
                }

                // 发送命令
                await _powerShellProcess.StandardInput.WriteLineAsync(command);
                await _powerShellProcess.StandardInput.FlushAsync();

                // AI 2026-03-11: 稍微延迟以确保命令被执行
                await Task.Delay(100);

                if (!waitForResponse)
                {
                    return null;
                }

                // 等待响应
                return await WaitForOutputAsync();
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"发送命令失败: {ex.Message}");
                throw;
            }
        }

        /*******************************************************************************
        * 函数名称：SendCommandWithAttachmentAsync
        * 函数描述：发送带附件的命令(将任务明细通过管道传递给Codebuddy CLI)
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           taskDetails - 任务明细内容
        *           query - 用户查询
        *           agentName - Agent名称(可选)
        * 返回结果：Task<string?> - 命令输出结果
        *******************************************************************************/
        public async Task<string?> SendCommandWithAttachmentAsync(string taskDetails, string query, string? agentName = null)
        {
            try
            {
                // AI 2026-03-11: 构建完整的输入内容，包含任务明细作为上下文
                var inputBuilder = new StringBuilder();

                if (!string.IsNullOrEmpty(taskDetails))
                {
                    inputBuilder.AppendLine("=== 任务明细 ===");
                    inputBuilder.AppendLine(taskDetails);
                    inputBuilder.AppendLine();
                    inputBuilder.AppendLine("=== 用户查询 ===");
                }

                inputBuilder.AppendLine(query);

                string fullInput = inputBuilder.ToString();

                // AI 2026-03-11: 构建Codebuddy CLI命令
                var commandBuilder = new StringBuilder();
                commandBuilder.Append($"& \"{_codebuddyPath}\" cli");

                // AI 2026-03-11: 如果指定了Agent，添加--agent参数
                if (!string.IsNullOrEmpty(agentName))
                {
                    commandBuilder.Append($" --agent \"{agentName}\"");
                }

                // AI 2026-03-11: 通过管道传递输入
                string command = $"{commandBuilder.ToString()} << 'EOF'\n{fullInput}\nEOF";

                return await SendCommandAsync(command, true);
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"发送带附件命令失败: {ex.Message}");
                throw;
            }
        }

        /*******************************************************************************
        * 函数名称：ExecuteInteractiveSessionAsync
        * 函数描述：执行交互式会话，支持多次交互
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           initialContext - 初始上下文(任务明细)
        *           queries - 查询列表
        *           agentName - Agent名称(可选)
        * 返回结果：Task<List<string>> - 所有查询的响应结果
        *******************************************************************************/
        public async Task<List<string>> ExecuteInteractiveSessionAsync(string initialContext, List<string> queries, string? agentName = null)
        {
            var results = new List<string>();

            try
            {
                // AI 2026-03-11: 设置初始上下文
                if (!string.IsNullOrEmpty(initialContext))
                {
                    string contextCommand = $"& \"{_codebuddyPath}\" cli --context << 'EOF'\n{initialContext}\nEOF";
                    await SendCommandAsync(contextCommand, true);
                }

                // AI 2026-03-11: 逐个执行查询
                foreach (var query in queries)
                {
                    if (_cancellationTokenSource?.Token.IsCancellationRequested == true)
                    {
                        break;
                    }

                    string? response = await SendCommandWithAttachmentAsync("", query, agentName);
                    if (response != null)
                    {
                        results.Add(response);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"执行交互式会话失败: {ex.Message}");
                throw;
            }

            return results;
        }

        /*******************************************************************************
        * 函数名称：WaitForOutputAsync
        * 函数描述：等待输出
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task<string> - 输出内容
        *******************************************************************************/
        private async Task<string> WaitForOutputAsync()
        {
            int elapsed = 0;
            int checkInterval = 100;

            while (elapsed < _timeoutMs)
            {
                if (_cancellationTokenSource?.Token.IsCancellationRequested == true)
                {
                    throw new OperationCanceledException("操作已取消");
                }

                lock (_outputLock)
                {
                    if (_outputBuffer.Length > 0)
                    {
                        string output = _outputBuffer.ToString();
                        _outputBuffer.Clear();
                        return output;
                    }
                }

                await Task.Delay(checkInterval);
                elapsed += checkInterval;
            }

            return string.Empty;
        }

        /*******************************************************************************
        * 函数名称：GetLatestOutput
        * 函数描述：获取最新的输出内容
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：string - 输出内容
        *******************************************************************************/
        public string GetLatestOutput()
        {
            lock (_outputLock)
            {
                string output = _outputBuffer.ToString();
                _outputBuffer.Clear();
                return output;
            }
        }

        /*******************************************************************************
        * 函数名称：SendUserInputAsync
        * 函数描述：发送用户输入到PowerShell管道
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           input - 用户输入
        * 返回结果：Task - 异步任务
        *******************************************************************************/
        public async Task SendUserInputAsync(string input)
        {
            if (_powerShellProcess == null || _powerShellProcess.HasExited)
            {
                throw new InvalidOperationException("PowerShell进程未运行");
            }

            try
            {
                // AI 2026-03-11: 直接发送用户输入到PowerShell
                await _powerShellProcess.StandardInput.WriteLineAsync(input);
                await _powerShellProcess.StandardInput.FlushAsync();
            }
            catch (Exception ex)
            {
                ErrorReceived?.Invoke(this, $"发送用户输入失败: {ex.Message}");
                throw;
            }
        }

        /*******************************************************************************
        * 函数名称：ClearOutputBuffer
        * 函数描述：清空输出缓冲区
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        public void ClearOutputBuffer()
        {
            lock (_outputLock)
            {
                _outputBuffer.Clear();
            }
        }

        /*******************************************************************************
        * 函数名称：Dispose
        * 函数描述：释放资源
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：void
        *******************************************************************************/
        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;

            try
            {
                StopAsync().Wait();
            }
            catch { }

            _cancellationTokenSource?.Dispose();
            _powerShellProcess?.Dispose();
        }
    }
}

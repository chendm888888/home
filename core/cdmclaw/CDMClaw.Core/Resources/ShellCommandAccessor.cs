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
* 文 件 名：ShellCommandAccessor.cs
* 模块名称：Shell命令执行器
* 功能说明：执行本地Shell命令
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
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace CDMClaw.Core.Resources
{
    /// <summary>
    /// Shell命令执行器
    /// </summary>
    public class ShellCommandAccessor : IResourceAccessor
    {
        public string Name => "Shell";
        public string ResourceType => "shell";

        /*******************************************************************************
        * 函数名称：ExecuteCommandAsync
        * 函数描述：执行Shell命令（内部方法）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           command - 命令内容
        *           timeout - 超时时间（秒）
        * 返回结果：Task<ResourceResult> - 执行结果
        *******************************************************************************/
        public async Task<ResourceResult> ExecuteCommandAsync(string command, int timeout = 60)
        {
            try
            {
                bool isWindows = Environment.OSVersion.Platform == PlatformID.Win32NT;
                string shell = isWindows ? "cmd.exe" : "/bin/bash";
                string args = isWindows ? $"/c {command}" : $"-c \"{command}\"";

                var processInfo = new ProcessStartInfo
                {
                    FileName = shell,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using (var process = Process.Start(processInfo))
                {
                    if (process == null)
                    {
                        return new ResourceResult
                        {
                            Success = false,
                            ErrorMessage = "无法启动进程"
                        };
                    }

                    // 等待进程完成或超时
                    var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeout));
                    var exitTask = process.WaitForExitAsync();

                    if (await Task.WhenAny(exitTask, timeoutTask) == timeoutTask)
                    {
                        process.Kill();
                        return new ResourceResult
                        {
                            Success = false,
                            ErrorMessage = $"命令执行超时（{timeout}秒）"
                        };
                    }

                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    string fullOutput = output;
                    if (!string.IsNullOrEmpty(error))
                    {
                        fullOutput += $"\n[错误输出]\n{error}";
                    }

                    return new ResourceResult
                    {
                        Success = process.ExitCode == 0,
                        Content = fullOutput,
                        ErrorMessage = process.ExitCode != 0 ? $"命令返回退出码: {process.ExitCode}" : "",
                        Metadata = new System.Collections.Generic.Dictionary<string, string>
                        {
                            { "ExitCode", process.ExitCode.ToString() }
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"执行命令异常: {ex.Message}"
                };
            }
        }

        // 实现IResourceAccessor接口（Shell特殊处理）
        public async Task<ResourceResult> ReadAsync(string path)
        {
            return await ExecuteCommandAsync(path);
        }

        public async Task<ResourceResult> WriteAsync(string path, string content)
        {
            // Shell不支持写入，返回错误
            return await Task.FromResult(new ResourceResult
            {
                Success = false,
                ErrorMessage = "Shell资源不支持写入操作"
            });
        }

        public async Task<bool> ExistsAsync(string path)
        {
            // 检查命令是否可用
            var result = await ExecuteCommandAsync($"where {path} 2>nul || which {path} 2>/dev/null || echo notfound", 5);
            return result.Success && !result.Content.Contains("notfound");
        }

        public async Task<ResourceResult[]> ListAsync(string path)
        {
            return await Task.FromResult(new[]
            {
                new ResourceResult
                {
                    Success = false,
                    ErrorMessage = "Shell资源不支持列表操作"
                }
            });
        }
    }
}

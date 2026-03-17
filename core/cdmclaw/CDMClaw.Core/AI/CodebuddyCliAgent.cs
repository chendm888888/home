using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// Codebuddy CLI Agent 实现。
    /// </summary>
    public class CodebuddyCliAgent : IAIAgent, IDisposable
    {
        private readonly AgentConfig _config;
        private readonly string _executablePath;
        private readonly int _timeoutMs;
        private Process? _cliProcess;

        public string Name => _config.Name;
        public string AgentType => "CodebuddyCLI";
        public Process? CliProcess => _cliProcess;

        public CodebuddyCliAgent(AgentConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _executablePath = (config.ApiEndpoint ?? string.Empty).Trim();
            _timeoutMs = config.MaxTokens > 0 ? config.MaxTokens * 1000 : 300000;
        }

        public async Task<AIAgentResponse> SendMessageAsync(string message, string? context = null)
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                return CreateConfigurationError("Codebuddy CLI 路径未配置，请在 Agent 设置中将“API端点URL”填写为 codebuddy 或完整可执行文件路径。");
            }

            try
            {
                string input = BuildInput(message, context);
                using var process = new Process { StartInfo = CreateProcessStartInfo("cli", redirectInput: true) };
                process.Start();

                if (process.HasExited)
                {
                    string startupError = await process.StandardError.ReadToEndAsync();
                    return CreateExecutionError(process.ExitCode, startupError, "Codebuddy CLI 启动后立即退出。");
                }

                try
                {
                    await process.StandardInput.WriteAsync(input);
                    process.StandardInput.Close();
                }
                catch (Exception ex)
                {
                    string outputOnWriteFailure = await process.StandardOutput.ReadToEndAsync();
                    string errorOnWriteFailure = await process.StandardError.ReadToEndAsync();
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = BuildWriteFailureMessage("Codebuddy CLI", ex, errorOnWriteFailure, outputOnWriteFailure)
                    };
                }

                Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
                Task<string> errorTask = process.StandardError.ReadToEndAsync();
                Task processExitTask = Task.Run(() => process.WaitForExit());
                Task timeoutTask = Task.Delay(_timeoutMs);

                Task completedTask = await Task.WhenAny(processExitTask, timeoutTask);
                if (completedTask == timeoutTask)
                {
                    TryKill(process);
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = $"Codebuddy CLI 执行超时 ({_timeoutMs}ms)"
                    };
                }

                string output = await outputTask;
                string error = await errorTask;
                if (process.ExitCode != 0)
                {
                    return CreateExecutionError(process.ExitCode, error, "Codebuddy CLI 执行失败。");
                }

                return new AIAgentResponse
                {
                    Content = output,
                    Success = true,
                    TotalTokens = output.Length
                };
            }
            catch (Exception ex)
            {
                return new AIAgentResponse
                {
                    Success = false,
                    ErrorMessage = $"Codebuddy CLI 执行异常: {ex.Message}"
                };
            }
        }

        private async Task InitializeProcessAsync()
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                throw new InvalidOperationException("Codebuddy CLI 路径未配置。");
            }

            try
            {
                DisposeProcess();

                _cliProcess = new Process
                {
                    StartInfo = CreateProcessStartInfo("cli", redirectInput: true)
                };

                _cliProcess.Start();
                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                throw new Exception($"初始化 Codebuddy CLI 进程失败: {ex.Message}");
            }
        }

        private async Task ReadOutputAsync(Process process, StringBuilder outputBuilder, StringBuilder errorBuilder)
        {
            Task readTask = Task.Run(() =>
            {
                try
                {
                    char[] buffer = new char[5000];
                    int charsRead = process.StandardOutput.Read(buffer, 0, buffer.Length);
                    if (charsRead > 0)
                    {
                        outputBuilder.Append(new string(buffer, 0, charsRead));
                    }

                    if (!process.StandardError.EndOfStream)
                    {
                        char[] errorBuffer = new char[1000];
                        int errorCharsRead = process.StandardError.Read(errorBuffer, 0, errorBuffer.Length);
                        if (errorCharsRead > 0)
                        {
                            errorBuilder.Append(new string(errorBuffer, 0, errorCharsRead));
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorBuilder.AppendLine($"读取输出错误: {ex.Message}");
                }
            });

            Task timeoutTask = Task.Delay(5000);
            await Task.WhenAny(readTask, timeoutTask);
        }

        public void Dispose()
        {
            DisposeProcess();
        }

        private string BuildInput(string message, string? context)
        {
            var builder = new StringBuilder();

            if (!string.IsNullOrEmpty(context))
            {
                builder.AppendLine("=== 上下文信息 ===");
                builder.AppendLine(context);
                builder.AppendLine();
                builder.AppendLine("=== 用户请求 ===");
            }

            builder.AppendLine(message);
            return builder.ToString();
        }

        public async Task<bool> TestConnectionAsync()
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                return false;
            }

            try
            {
                using var process = new Process
                {
                    StartInfo = CreateProcessStartInfo("--version", redirectInput: false)
                };

                process.Start();
                bool exited = process.WaitForExit(5000);
                return exited && process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }

        public string GetModelInfo()
        {
            return $"Codebuddy CLI Agent - Path: {_executablePath}, Timeout: {_timeoutMs}ms";
        }

        public async Task<AIAgentResponse> ExecuteWithArgumentsAsync(string arguments, string? input = null)
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                return CreateConfigurationError("Codebuddy CLI 路径未配置，请先在 Agent 设置中填写可执行文件路径。");
            }

            try
            {
                using var process = new Process
                {
                    StartInfo = CreateProcessStartInfo(arguments, redirectInput: !string.IsNullOrEmpty(input))
                };

                process.Start();

                if (!string.IsNullOrEmpty(input))
                {
                    await process.StandardInput.WriteAsync(input);
                    process.StandardInput.Close();
                }

                Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
                Task<string> errorTask = process.StandardError.ReadToEndAsync();
                bool exited = process.WaitForExit(_timeoutMs);
                string output = await outputTask;
                string error = await errorTask;

                if (!exited)
                {
                    TryKill(process);
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = $"Codebuddy CLI 执行超时 ({_timeoutMs}ms)"
                    };
                }

                if (process.ExitCode != 0)
                {
                    return CreateExecutionError(process.ExitCode, error, "Codebuddy CLI 执行失败。");
                }

                return new AIAgentResponse
                {
                    Content = output,
                    Success = true,
                    TotalTokens = output.Length
                };
            }
            catch (Exception ex)
            {
                return new AIAgentResponse
                {
                    Success = false,
                    ErrorMessage = $"Codebuddy CLI 执行异常: {ex.Message}"
                };
            }
        }

        private ProcessStartInfo CreateProcessStartInfo(string arguments, bool redirectInput)
        {
            return new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c \"{BuildShellCommand(arguments)}\"",
                RedirectStandardInput = redirectInput,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardInputEncoding = Encoding.UTF8,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
        }

        private string BuildShellCommand(string arguments)
        {
            string executable = QuoteCommandToken(_executablePath);
            if (string.IsNullOrWhiteSpace(arguments))
            {
                return executable;
            }

            return $"{executable} {arguments}";
        }

        private static string QuoteCommandToken(string value)
        {
            string trimmedValue = (value ?? string.Empty).Trim();
            if (trimmedValue.StartsWith("\"", StringComparison.Ordinal) &&
                trimmedValue.EndsWith("\"", StringComparison.Ordinal))
            {
                return trimmedValue;
            }

            return trimmedValue.IndexOf(' ') >= 0 ? $"\"{trimmedValue}\"" : trimmedValue;
        }

        private static string BuildWriteFailureMessage(string agentDisplayName, Exception exception, string error, string output)
        {
            string detail = FirstNonEmpty(error, output, exception.Message);
            return $"{agentDisplayName} 写入标准输入失败。{detail}";
        }

        private static AIAgentResponse CreateConfigurationError(string message)
        {
            return new AIAgentResponse
            {
                Success = false,
                ErrorMessage = message
            };
        }

        private static AIAgentResponse CreateExecutionError(int exitCode, string error, string fallbackMessage)
        {
            string detail = string.IsNullOrWhiteSpace(error) ? fallbackMessage : error.Trim();
            return new AIAgentResponse
            {
                Success = false,
                ErrorMessage = $"退出码 {exitCode}: {detail}"
            };
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return string.Empty;
        }

        private void DisposeProcess()
        {
            if (_cliProcess == null)
            {
                return;
            }

            try
            {
                if (!_cliProcess.HasExited)
                {
                    _cliProcess.Kill(true);
                }
            }
            catch
            {
            }
            finally
            {
                _cliProcess.Dispose();
                _cliProcess = null;
            }
        }

        private static void TryKill(Process process)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(true);
                }
            }
            catch
            {
            }
        }
    }
}

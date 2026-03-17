using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// Codebuddy CLI agent implementation.
    /// Uses cmd pipe input and file-based output capture for non-interactive runs.
    /// </summary>
    public class CodebuddyCliAgent : IAIAgent, IDisposable
    {
        private readonly AgentConfig _config;
        private readonly string _executablePath;
        private readonly int _timeoutMs;
        private readonly string _cliUserProfileRoot;
        private readonly string _cliDataRoot;
        private Process? _cliProcess;

        public string Name => _config.Name;
        public string AgentType => "CodebuddyCLI";
        public Process? CliProcess => _cliProcess;

        public CodebuddyCliAgent(AgentConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _executablePath = (config.ApiEndpoint ?? string.Empty).Trim();
            _timeoutMs = config.MaxTokens > 0 ? config.MaxTokens * 1000 : 300000;
            _cliUserProfileRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".cli-home", "codebuddy-user");
            _cliDataRoot = Path.Combine(_cliUserProfileRoot, ".codebuddy");
        }

        public async Task<AIAgentResponse> SendMessageAsync(string message, string? context = null)
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                return CreateConfigurationError("Codebuddy CLI 路径未配置，请在 Agent 设置中填写可执行文件路径。");
            }

            string inputFile = Path.GetTempFileName();
            string outputFile = Path.GetTempFileName();
            string errorFile = Path.GetTempFileName();

            try
            {
                string input = BuildInput(message, context);
                await File.WriteAllTextAsync(inputFile, input, Encoding.UTF8);
                EnsureCliStateReady();
                EnsureProjectSessionDirectory();

                using var process = new Process
                {
                    StartInfo = CreateShellProcessStartInfo(BuildPipeCommand(inputFile, outputFile, errorFile))
                };

                process.Start();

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

                string output = await ReadTempFileAsync(outputFile);
                string error = await ReadTempFileAsync(errorFile);

                if (process.ExitCode != 0 || (string.IsNullOrWhiteSpace(output) && !string.IsNullOrWhiteSpace(error)))
                {
                    return CreateExecutionError(process.ExitCode, error, "Codebuddy CLI 执行失败。");
                }

                if (string.IsNullOrWhiteSpace(output))
                {
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = "Codebuddy CLI 未返回任何输出。"
                    };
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
            finally
            {
                TryDeleteTempFile(inputFile);
                TryDeleteTempFile(outputFile);
                TryDeleteTempFile(errorFile);
            }
        }

        public Task<bool> TestConnectionAsync()
        {
            if (string.IsNullOrWhiteSpace(_executablePath))
            {
                return Task.FromResult(false);
            }

            string outputFile = Path.GetTempFileName();
            string errorFile = Path.GetTempFileName();

            try
            {
                EnsureCliStateReady();

                using var process = new Process
                {
                    StartInfo = CreateShellProcessStartInfo(BuildDirectCommand("--version", outputFile, errorFile))
                };

                process.Start();
                bool exited = process.WaitForExit(5000);
                return Task.FromResult(exited && process.ExitCode == 0);
            }
            catch
            {
                return Task.FromResult(false);
            }
            finally
            {
                TryDeleteTempFile(outputFile);
                TryDeleteTempFile(errorFile);
            }
        }

        public string GetModelInfo()
        {
            return $"Codebuddy CLI Agent - Path: {_executablePath}, Timeout: {_timeoutMs}ms";
        }

        public void Dispose()
        {
            DisposeProcess();
        }

        private string BuildInput(string message, string? context)
        {
            var builder = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(context))
            {
                builder.AppendLine("=== 上下文信息 ===");
                builder.AppendLine(context);
                builder.AppendLine();
                builder.AppendLine("=== 用户请求 ===");
            }

            builder.AppendLine(message);
            return builder.ToString();
        }

        private void EnsureProjectSessionDirectory()
        {
            string projectRoot = Path.Combine(_cliDataRoot, "projects", BuildProjectDirectoryName(Environment.CurrentDirectory));

            Directory.CreateDirectory(projectRoot);
        }

        private void EnsureCliStateReady()
        {
            Directory.CreateDirectory(_cliUserProfileRoot);
            Directory.CreateDirectory(_cliDataRoot);
            Directory.CreateDirectory(Path.Combine(_cliDataRoot, "projects"));
            Directory.CreateDirectory(Path.Combine(_cliDataRoot, "logs"));
            Directory.CreateDirectory(Path.Combine(_cliDataRoot, "local_storage"));
            Directory.CreateDirectory(Path.Combine(_cliUserProfileRoot, "AppData", "Local"));
            Directory.CreateDirectory(Path.Combine(_cliUserProfileRoot, "AppData", "Roaming"));

            SeedCliState();
        }

        private void SeedCliState()
        {
            string sourceRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codebuddy");
            if (!Directory.Exists(sourceRoot))
            {
                return;
            }

            CopyFileIfMissing(Path.Combine(sourceRoot, ".mcp-migrated"), Path.Combine(_cliDataRoot, ".mcp-migrated"));
            CopyFileIfMissing(Path.Combine(sourceRoot, "settings.json"), Path.Combine(_cliDataRoot, "settings.json"));
            CopyFileIfMissing(Path.Combine(sourceRoot, "user-state.json"), Path.Combine(_cliDataRoot, "user-state.json"));
            CopyFileIfMissing(Path.Combine(sourceRoot, "mcp.json"), Path.Combine(_cliDataRoot, "mcp.json"));
            CopyFileIfMissing(Path.Combine(sourceRoot, "instances.json"), Path.Combine(_cliDataRoot, "instances.json"));
            CopyFileIfMissing(Path.Combine(sourceRoot, "history.jsonl"), Path.Combine(_cliDataRoot, "history.jsonl"));

            CopyDirectoryIfMissing(Path.Combine(sourceRoot, "local_storage"), Path.Combine(_cliDataRoot, "local_storage"));
            CopyDirectoryIfMissing(Path.Combine(sourceRoot, "plugins"), Path.Combine(_cliDataRoot, "plugins"));
            CopyDirectoryIfMissing(Path.Combine(sourceRoot, "rules"), Path.Combine(_cliDataRoot, "rules"));
            CopyDirectoryIfMissing(Path.Combine(sourceRoot, "skills"), Path.Combine(_cliDataRoot, "skills"));
        }

        private static string BuildProjectDirectoryName(string path)
        {
            string fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var builder = new StringBuilder(fullPath.Length);

            foreach (char ch in fullPath)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    builder.Append(ch);
                }
                else
                {
                    builder.Append('-');
                }
            }

            return builder.ToString().Trim('-');
        }

        private ProcessStartInfo CreateShellProcessStartInfo(string command)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c \"{command}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Environment.CurrentDirectory
            };

            ApplyCliEnvironment(startInfo);
            return startInfo;
        }

        private void ApplyCliEnvironment(ProcessStartInfo startInfo)
        {
            string localAppData = Path.Combine(_cliUserProfileRoot, "AppData", "Local");
            string roamingAppData = Path.Combine(_cliUserProfileRoot, "AppData", "Roaming");

            startInfo.Environment["USERPROFILE"] = _cliUserProfileRoot;
            startInfo.Environment["HOME"] = _cliUserProfileRoot;
            startInfo.Environment["LOCALAPPDATA"] = localAppData;
            startInfo.Environment["APPDATA"] = roamingAppData;
        }

        private string BuildPipeCommand(string inputFilePath, string outputFilePath, string errorFilePath)
        {
            return $"type \"{inputFilePath}\" | {BuildShellCommand("-p --output-format text")} 1>\"{outputFilePath}\" 2>\"{errorFilePath}\"";
        }

        private string BuildDirectCommand(string arguments, string outputFilePath, string errorFilePath)
        {
            return $"{BuildShellCommand(arguments)} 1>\"{outputFilePath}\" 2>\"{errorFilePath}\"";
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

        private static async Task<string> ReadTempFileAsync(string path)
        {
            if (!File.Exists(path))
            {
                return string.Empty;
            }

            return await File.ReadAllTextAsync(path, Encoding.UTF8);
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

        private static void TryDeleteTempFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }

        private static void CopyFileIfMissing(string sourcePath, string destinationPath)
        {
            try
            {
                if (!File.Exists(sourcePath) || File.Exists(destinationPath))
                {
                    return;
                }

                string? destinationDirectory = Path.GetDirectoryName(destinationPath);
                if (!string.IsNullOrWhiteSpace(destinationDirectory))
                {
                    Directory.CreateDirectory(destinationDirectory);
                }

                File.Copy(sourcePath, destinationPath, false);
            }
            catch
            {
            }
        }

        private static void CopyDirectoryIfMissing(string sourceDirectory, string destinationDirectory)
        {
            try
            {
                if (!Directory.Exists(sourceDirectory))
                {
                    return;
                }

                if (!Directory.Exists(destinationDirectory))
                {
                    Directory.CreateDirectory(destinationDirectory);
                }

                foreach (string directory in Directory.GetDirectories(sourceDirectory, "*", SearchOption.AllDirectories))
                {
                    string relativePath = Path.GetRelativePath(sourceDirectory, directory);
                    Directory.CreateDirectory(Path.Combine(destinationDirectory, relativePath));
                }

                foreach (string file in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
                {
                    string relativePath = Path.GetRelativePath(sourceDirectory, file);
                    string destinationPath = Path.Combine(destinationDirectory, relativePath);
                    if (!File.Exists(destinationPath))
                    {
                        string? destinationPathDirectory = Path.GetDirectoryName(destinationPath);
                        if (!string.IsNullOrWhiteSpace(destinationPathDirectory))
                        {
                            Directory.CreateDirectory(destinationPathDirectory);
                        }

                        File.Copy(file, destinationPath, false);
                    }
                }
            }
            catch
            {
            }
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

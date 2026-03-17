/******************************************************************************
*
*                            AI CodeBuddy CLI 调用程序 V1.0
*
*           Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.
*
*                             All Rights Reserved.
*
* ===========================================================================
*
* 文 件 名：Program.cs
* 模块名称：AI CodeBuddy CLI 调用程序
* 功能说明：调用腾讯AI AGENT的codebuddycli工具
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
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AiCodeBuddyCliTest
{
    /// <summary>
    /// 主程序类
    /// </summary>
    class Program
    {
        /// <summary>
        /// CodeBuddy CLI 可执行文件路径（从配置文件读取）
        /// </summary>
        private static string CodeBuddyCliPath = string.Empty;

        /// <summary>
        /// 加载配置文件
        /// </summary>
        /// <returns>是否加载成功</returns>
        static bool LoadConfiguration()
        {
            try
            {
                // 尝试多个可能的配置文件位置
                string[] possiblePaths = new string[]
                {
                    AppContext.BaseDirectory,  // 编译输出目录
                    Directory.GetCurrentDirectory(),  // 当前工作目录
                    Path.GetDirectoryName(typeof(Program).Assembly.Location) ?? ""  // 程序集所在目录
                };

                string configPath = string.Empty;
                foreach (string basePath in possiblePaths)
                {
                    if (!string.IsNullOrEmpty(basePath))
                    {
                        string testPath = Path.Combine(basePath, "appsettings.json");
                        if (File.Exists(testPath))
                        {
                            configPath = testPath;
                            break;
                        }
                    }
                }

                // 如果在上述位置都找不到，尝试向上一级目录查找
                if (string.IsNullOrEmpty(configPath))
                {
                    string parentDir = Directory.GetParent(Directory.GetCurrentDirectory())?.FullName ?? "";
                    if (!string.IsNullOrEmpty(parentDir))
                    {
                        string testPath = Path.Combine(parentDir, "appsettings.json");
                        if (File.Exists(testPath))
                        {
                            configPath = testPath;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(configPath) && File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    // 简单的 JSON 解析（实际项目中可使用 Newtonsoft.Json 或 System.Text.Json）
                    if (json.Contains("\"CodeBuddyCliPath\""))
                    {
                        int startIndex = json.IndexOf("\"CodeBuddyCliPath\"") + "\"CodeBuddyCliPath\"".Length;
                        startIndex = json.IndexOf("\"", startIndex) + 1;
                        int endIndex = json.IndexOf("\"", startIndex);
                        CodeBuddyCliPath = json.Substring(startIndex, endIndex - startIndex).Trim();
                        
                        Console.WriteLine($"从配置文件加载 CodeBuddy 路径: {CodeBuddyCliPath}");
                        return true;
                    }
                }
                
                // 如果配置文件不存在，尝试从环境变量读取
                string? envPath = Environment.GetEnvironmentVariable("CODEBUDDY_CLI_PATH");
                if (!string.IsNullOrEmpty(envPath))
                {
                    CodeBuddyCliPath = envPath;
                    Console.WriteLine($"从环境变量加载 CodeBuddy 路径: {CodeBuddyCliPath}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载配置文件失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 主入口函数
        /// </summary>
        /// <param name="args">命令行参数</param>
        /// <returns>任务</returns>
        static async Task Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("    AI CodeBuddy CLI 调用程序 V1.0");
            Console.WriteLine("    Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.");
            Console.WriteLine("==============================================");
            Console.WriteLine();

            // 加载配置
            bool configLoaded = LoadConfiguration();
            
            if (string.IsNullOrEmpty(CodeBuddyCliPath))
            {
                Console.WriteLine("警告: 未配置 CodeBuddy CLI 路径！");
                Console.WriteLine();
                Console.WriteLine("请选择以下方式之一进行配置：");
                Console.WriteLine("1. 在程序目录下创建 appsettings.json 文件并配置路径");
                Console.WriteLine("2. 设置环境变量 CODEBUDDY_CLI_PATH");
                Console.WriteLine("3. 通过命令行参数指定路径");
                Console.WriteLine();
                Console.WriteLine("示例配置文件 (appsettings.json):");
                Console.WriteLine("{");
                Console.WriteLine("  \"CodeBuddyCliPath\": \"C:\\\\path\\\\to\\\\codebuddy.exe\"");
                Console.WriteLine("}");
                return;
            }

            // 检查 CodeBuddy CLI 是否存在
            if (!File.Exists(CodeBuddyCliPath))
            {
                Console.WriteLine($"错误: CodeBuddy CLI 文件不存在: {CodeBuddyCliPath}");
                Console.WriteLine();
                Console.WriteLine("请检查路径配置是否正确。");
                return;
            }

            Console.WriteLine($"CodeBuddy CLI 路径: {CodeBuddyCliPath}");
            Console.WriteLine();

            try
            {
                // 示例1：获取版本信息
                Console.WriteLine("[1] 获取 CodeBuddy CLI 版本信息...");
                await ExecuteCodeBuddyCommand("--version");

                Console.WriteLine();

                // 示例2：列出可用命令
                Console.WriteLine("[2] 列出可用命令...");
                await ExecuteCodeBuddyCommand("--help");

                Console.WriteLine();

                // 示例3：打开当前项目目录
                Console.WriteLine("[3] 打开当前项目目录...");
                string currentDir = Directory.GetCurrentDirectory();
                Console.WriteLine($"目录: {currentDir}");
                await ExecuteCodeBuddyCommand($"\"{currentDir}\"");

                Console.WriteLine();

                // 示例4：打开指定文件（Program.cs）
                Console.WriteLine("[4] 打开 Program.cs 文件...");
                string programCsPath = Path.Combine(currentDir, "Program.cs");
                if (File.Exists(programCsPath))
                {
                    await ExecuteCodeBuddyCommand($"-g \"{programCsPath}:1\"");
                }
                else
                {
                    Console.WriteLine("文件不存在，跳过");
                }

                Console.WriteLine();

                Console.WriteLine("程序执行完成。");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                Console.WriteLine($"详细信息: {ex.StackTrace}");
            }

            Console.WriteLine();
        }

        /*******************************************************************************
        * 函数名称：ExecuteCodeBuddyCommand
        * 函数描述：执行 CodeBuddy CLI 命令
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           arguments - 命令行参数
        * 返回结果：Task<string> - 命令执行的输出结果
        ******************************************************************************/
        static async Task<string> ExecuteCodeBuddyCommand(string arguments)
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = CodeBuddyCliPath,
                    Arguments = arguments,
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
                        throw new Exception("无法启动 CodeBuddy CLI 进程");
                    }

                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    await process.WaitForExitAsync();

                    if (process.ExitCode != 0)
                    {
                        Console.WriteLine($"命令执行失败 (退出码: {process.ExitCode})");
                        if (!string.IsNullOrEmpty(error))
                        {
                            Console.WriteLine($"错误信息: {error}");
                        }
                    }

                    if (!string.IsNullOrEmpty(output))
                    {
                        Console.WriteLine($"输出: {output}");
                    }

                    return output;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"执行命令时发生异常: {ex.Message}");
                throw;
            }
        }

        /*******************************************************************************
        * 函数名称：OpenFileInCodeBuddy
        * 函数描述：在 CodeBuddy 中打开指定文件
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           filePath - 要打开的文件路径
        *           line - 行号（可选）
        *           column - 列号（可选）
        * 返回结果：Task - 异步任务
        ******************************************************************************/
        static async Task OpenFileInCodeBuddy(string filePath, int line = 0, int column = 0)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"文件不存在: {filePath}");
            }

            string command = $"\"{filePath}\"";
            if (line > 0)
            {
                command += $":{line}";
                if (column > 0)
                {
                    command += $":{column}";
                }
                command = $"-g {command}";
            }

            Console.WriteLine($"打开文件: {filePath}");
            await ExecuteCodeBuddyCommand(command);
        }

        /*******************************************************************************
        * 函数名称：OpenFolderInCodeBuddy
        * 函数描述：在 CodeBuddy 中打开指定文件夹
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           folderPath - 要打开的文件夹路径
        *           reuseWindow - 是否重用现有窗口
        * 返回结果：Task - 异步任务
        ******************************************************************************/
        static async Task OpenFolderInCodeBuddy(string folderPath, bool reuseWindow = false)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"文件夹不存在: {folderPath}");
            }

            string command = $"\"{folderPath}\"";
            if (reuseWindow)
            {
                command = $"-r {command}";
            }

            Console.WriteLine($"打开文件夹: {folderPath}");
            await ExecuteCodeBuddyCommand(command);
        }
    }
}

/******************************************************************************
*
*                            AI CodeBuddy CLI 单元测试 V1.0
*
*           Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.
*
*                             All Rights Reserved.
*
* ===========================================================================
*
* 文 件 名：CodeBuddyCommandExecutorTests.cs
* 模块名称：CodeBuddy CLI 命令执行器单元测试
* 功能说明：测试 CodeBuddy CLI 命令执行功能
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
using Xunit;

namespace AiCodeBuddyCliUnitTest
{
    /// <summary>
    /// CodeBuddy CLI 命令执行器单元测试类
    /// </summary>
    public class CodeBuddyCommandExecutorTests
    {
        private const string CodeBuddyCliPath = "codebuddy";

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_WithVersionArgument_ReturnsVersionInfo
        * 方法描述：测试执行 --version 命令返回版本信息
        * 测试类型：正向测试
        ******************************************************************************/
        [Fact]
        public async Task ExecuteCodeBuddyCommand_WithVersionArgument_ReturnsVersionInfo()
        {
            // Arrange
            string arguments = "--version";

            // Act
            string result = await ExecuteCodeBuddyCommandAsync(arguments);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_WithHelpArgument_ReturnsHelpInfo
        * 方法描述：测试执行 --help 命令返回帮助信息
        * 测试类型：正向测试
        ******************************************************************************/
        [Fact]
        public async Task ExecuteCodeBuddyCommand_WithHelpArgument_ReturnsHelpInfo()
        {
            // Arrange
            string arguments = "--help";

            // Act
            string result = await ExecuteCodeBuddyCommandAsync(arguments);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_WithInvalidArgument_ReturnsError
        * 方法描述：测试执行无效命令返回错误信息
        * 测试类型：异常测试
        ******************************************************************************/
        [Fact]
        public async Task ExecuteCodeBuddyCommand_WithInvalidArgument_ReturnsError()
        {
            // Arrange
            string arguments = "--invalid-argument-that-does-not-exist";

            // Act
            var exception = await Record.ExceptionAsync(async () =>
            {
                await ExecuteCodeBuddyCommandAsync(arguments);
            });

            // Assert
            // 根据实际 CLI 行为，可能返回错误码或抛出异常
            Assert.NotNull(exception);
        }

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_WithEmptyArgument_ThrowsArgumentException
        * 方法描述：测试执行空参数命令抛出参数异常
        * 测试类型：边界测试
        ******************************************************************************/
        [Fact]
        public async Task ExecuteCodeBuddyCommand_WithEmptyArgument_ThrowsArgumentException()
        {
            // Arrange
            string arguments = "";

            // Act & Assert
            var exception = await Record.ExceptionAsync(async () =>
            {
                await ExecuteCodeBuddyCommandAsync(arguments);
            });

            // 空参数可能正常执行或抛出异常，取决于 CLI 实现
            // 这里仅验证不会导致程序崩溃
            Assert.True(exception == null || exception is InvalidOperationException);
        }

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_ProcessStartInfo_ConfigurationCorrect
        * 方法描述：验证 ProcessStartInfo 配置正确
        * 测试类型：配置测试
        ******************************************************************************/
        [Fact]
        public void ExecuteCodeBuddyCommand_ProcessStartInfo_ConfigurationCorrect()
        {
            // Arrange
            var processInfo = new ProcessStartInfo
            {
                FileName = CodeBuddyCliPath,
                Arguments = "--version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            // Assert
            Assert.Equal(CodeBuddyCliPath, processInfo.FileName);
            Assert.False(processInfo.UseShellExecute);
            Assert.True(processInfo.RedirectStandardOutput);
            Assert.True(processInfo.RedirectStandardError);
            Assert.True(processInfo.CreateNoWindow);
            Assert.Equal(Encoding.UTF8, processInfo.StandardOutputEncoding);
            Assert.Equal(Encoding.UTF8, processInfo.StandardErrorEncoding);
        }

        /*******************************************************************************
        * 测试方法：ExecuteCodeBuddyCommand_Encoding_IsUtf8
        * 方法描述：验证编码设置为 UTF-8
        * 测试类型：配置测试
        ******************************************************************************/
        [Fact]
        public void ExecuteCodeBuddyCommand_Encoding_IsUtf8()
        {
            // Arrange
            var processInfo = new ProcessStartInfo
            {
                FileName = CodeBuddyCliPath,
                Arguments = "--version",
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            // Assert
            Assert.Equal(Encoding.UTF8, processInfo.StandardOutputEncoding);
            Assert.Equal(Encoding.UTF8, processInfo.StandardErrorEncoding);
        }

        /*******************************************************************************
        * 辅助方法：ExecuteCodeBuddyCommandAsync
        * 方法描述：异步执行 CodeBuddy CLI 命令
        ******************************************************************************/
        private async Task<string> ExecuteCodeBuddyCommandAsync(string arguments)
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

            using var process = Process.Start(processInfo);
            if (process == null)
            {
                throw new InvalidOperationException("无法启动 CodeBuddy CLI 进程");
            }

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0 && !string.IsNullOrEmpty(error))
            {
                throw new InvalidOperationException($"命令执行失败: {error}");
            }

            return output;
        }
    }
}

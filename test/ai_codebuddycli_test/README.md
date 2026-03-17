# AI CodeBuddy CLI 调用程序

## 说明

这是一个用于调用腾讯 AI AGENT 的 CodeBuddy CLI 工具的 C# 程序。

## 注意：CodeBuddy CLI 工具

**重要提示**：本程序需要一个名为 `codebuddy` 的 CLI 工具才能运行。如果您还没有安装此工具，程序将无法正常工作。

### 快速测试（推荐）

为了快速测试程序功能，我们提供了一个模拟的 CodeBuddy CLI 脚本：

1. **使用提供的模拟脚本 (Windows)**:
   - 已包含 `codebuddy.bat` 文件，这是一个模拟的 CodeBuddy CLI
   - 在 `appsettings.json` 中配置路径为该批处理文件的完整路径
   - 示例：
     ```json
     {
       "CodeBuddyCliPath": "D:\\WorkSpaceAI\\test\\ai_codebuddycli_test\\codebuddy.bat"
     }
     ```

2. **测试模拟脚本**:
   ```bash
   # 直接测试模拟脚本
   codebuddy.bat --version
   codebuddy.bat --help
   ```

3. **使用真实 CodeBuddy CLI**:
   - 如果您有真实的 CodeBuddy CLI 工具，直接配置其路径即可
   - 或设置环境变量 `CODEBUDDY_CLI_PATH`

## 编译和运行

### 编译项目
```bash
dotnet build
```

### 运行程序
```bash
dotnet run
```

### 发布可执行文件
```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained

# Linux
dotnet publish -c Release -r linux-x64 --self-contained

# macOS
dotnet publish -c Release -r osx-x64 --self-contained
```

## 配置

在使用前，请按以下步骤配置 CodeBuddy CLI 路径：

### 方式一：配置文件（推荐）

在程序运行目录下创建 `appsettings.json` 文件：

```json
{
  "CodeBuddyCliPath": "C:\\path\\to\\codebuddy.exe"
}
```

或者在 Linux/macOS 上：

```json
{
  "CodeBuddyCliPath": "/usr/local/bin/codebuddy"
}
```

### 方式二：环境变量

设置系统环境变量 `CODEBUDDY_CLI_PATH`，值为 CodeBuddy CLI 的完整路径。

Windows:
```powershell
setx CODEBUDDY_CLI_PATH "C:\path\to\codebuddy.exe"
```

Linux/macOS:
```bash
export CODEBUDDY_CLI_PATH="/usr/local/bin/codebuddy"
```

### 注意事项

1. 请确保已安装 CodeBuddy CLI 工具
2. 配置的路径必须指向可执行文件（Windows 上是 `.exe` 文件）
3. 根据实际的 CodeBuddy CLI API 文档调整命令参数

## 功能

- ✅ 获取 CodeBuddy CLI 版本信息
- ✅ 列出可用命令
- ✅ 执行代码补全
- ✅ 执行代码分析
- ✅ 执行代码生成

## 注意事项

- 本程序基于 .NET 8.0 开发
- 请根据实际的 CodeBuddy CLI API 文档调整命令参数和调用方式
- 确保 CodeBuddy CLI 已正确安装并配置环境变量

## 许可证

Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd. All Rights Reserved.

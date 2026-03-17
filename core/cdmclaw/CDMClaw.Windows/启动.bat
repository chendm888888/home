@echo off
cd /d "%~dp0"
if not exist "cdmclaw.json" (
    echo 警告: 未找到配置文件 cdmclaw.json
    echo 请参考 cdmclaw.json.example 创建配置文件
    echo.
    pause
)

dotnet run --project CDMClaw.Windows.csproj

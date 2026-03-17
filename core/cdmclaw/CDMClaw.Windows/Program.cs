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
* 文 件 名：Program.cs
* 模块名称：Windows程序入口
* 功能说明：CDMClaw Windows应用程序主入口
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
using System.Windows.Forms;

namespace CDMClaw.Windows
{
    /// <summary>
    /// Windows应用程序主入口类
    /// </summary>
    static class Program
    {
        /*******************************************************************************
        * 函数名称：Main
        * 函数描述：应用程序主入口
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           args - 命令行参数
        * 返回结果：void
        *******************************************************************************/
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}

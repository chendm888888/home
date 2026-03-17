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
* 文 件 名：IAIAgent.cs
* 模块名称：AI Agent 接口
* 功能说明：定义AI Agent的通用接口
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

using System.Threading.Tasks;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// AI Agent 响应结果
    /// </summary>
    public class AIAgentResponse
    {
        /// <summary>
        /// 响应内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 使用的Token数量
        /// </summary>
        public int TotalTokens { get; set; }
    }

    /// <summary>
    /// AI Agent 接口
    /// </summary>
    public interface IAIAgent
    {
        /// <summary>
        /// Agent 名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Agent 类型（Claude、GPT、本地模型等）
        /// </summary>
        string AgentType { get; }

        /// <summary>
        /// 发送消息并获取响应
        /// </summary>
        /// <param name="message">用户消息</param>
        /// <param name="context">上下文信息</param>
        /// <returns>AI响应结果</returns>
        Task<AIAgentResponse> SendMessageAsync(string message, string? context = null);

        /// <summary>
        /// 测试连接
        /// </summary>
        /// <returns>是否连接成功</returns>
        Task<bool> TestConnectionAsync();

        /// <summary>
        /// 获取模型信息
        /// </summary>
        /// <returns>模型信息</returns>
        string GetModelInfo();
    }
}

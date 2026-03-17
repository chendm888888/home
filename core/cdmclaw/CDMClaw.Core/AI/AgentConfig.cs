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
* 文 件 名：AgentConfig.cs
* 模块名称：AI Agent 配置
* 功能说明：定义AI Agent的配置模型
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

using System.Collections.Generic;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// AI Agent 配置项
    /// </summary>
    public class AgentConfig
    {
        /// <summary>
        /// Agent 名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Agent 类型（claude、openai、local等）
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// API密钥
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// API端点URL
        /// </summary>
        public string ApiEndpoint { get; set; } = string.Empty;

        /// <summary>
        /// 模型名称
        /// </summary>
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// 最大Token数
        /// </summary>
        public int MaxTokens { get; set; } = 4096;

        /// <summary>
        /// 温度参数（0-2）
        /// </summary>
        public double Temperature { get; set; } = 0.7;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 优先级（数字越小优先级越高）
        /// </summary>
        public int Priority { get; set; } = 100;
    }

    /// <summary>
    /// Agent 配置集合
    /// </summary>
    public class AgentConfiguration
    {
        /// <summary>
        /// 默认Agent名称
        /// </summary>
        public string DefaultAgent { get; set; } = string.Empty;

        /// <summary>
        /// Agent配置列表
        /// </summary>
        public List<AgentConfig> Agents { get; set; } = new List<AgentConfig>();
    }
}

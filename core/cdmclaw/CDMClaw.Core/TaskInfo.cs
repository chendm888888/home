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
* 文 件 名：TaskInfo.cs
* 模块名称：任务信息
* 功能说明：定义任务信息类和任务状态枚举
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：1.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-11    AI Assistant     初试版本
*
******************************************************************************/

using System;
using System.Collections.Generic;

namespace CDMClaw.Core
{
    /// <summary>
    /// 任务状态枚举
    /// </summary>
    public enum TaskAIStatus
    {
        /// <summary>
        /// 待执行
        /// </summary>
        Pending = 0,

        /// <summary>
        /// 执行中
        /// </summary>
        Running = 1,

        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 2,

        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 3,

        /// <summary>
        /// 失败
        /// </summary>
        Failed = 4
    }

    /// <summary>
    /// 任务信息类
    /// </summary>
    public class TaskInfo
    {
        /// <summary>
        /// 任务名称
        /// </summary>
        public string Name { get; set; } = "新任务";

        /// <summary>
        /// 任务描述
        /// </summary>
        public string Description { get; set; } = string.Empty;

        public string SummaryText { get; set; } = string.Empty;

        public string DetailText { get; set; } = string.Empty;

        /// <summary>
        /// 产品ID
        /// </summary>
        public string RequirementId { get; set; } = string.Empty;

        public string ProductId { get; set; } = string.Empty;

        public string DeveloperName { get; set; } = string.Empty;

        public string RequirementStatus { get; set; } = string.Empty;

        /// <summary>
        /// 任务状态
        /// </summary>
        public TaskAIStatus Status { get; set; } = TaskAIStatus.Pending;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 开始执行时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 使用的Agent名称
        /// </summary>
        public string AgentName { get; set; } = string.Empty;

        /// <summary>
        /// 执行结果
        /// </summary>
        public string Result { get; set; } = string.Empty;

        /// <summary>
        /// 任务日志
        /// </summary>
        public List<string> Logs { get; set; } = new List<string>();

        /// <summary>
        /// 任务ID
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();
    }
}

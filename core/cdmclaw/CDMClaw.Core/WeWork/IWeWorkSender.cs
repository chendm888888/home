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
* 文 件 名：IWeWorkSender.cs
* 模块名称：企业微信发送接口
* 功能说明：定义企业微信消息发送接口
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

namespace CDMClaw.Core.WeWork
{
    /// <summary>
    /// 消息发送结果
    /// </summary>
    public class SendResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 消息ID
        /// </summary>
        public string MessageId { get; set; } = string.Empty;
    }

    /// <summary>
    /// 企业微信消息发送接口
    /// </summary>
    public interface IWeWorkSender
    {
        /// <summary>
        /// 发送文本消息
        /// </summary>
        /// <param name="content">文本内容</param>
        /// <returns>发送结果</returns>
        Task<SendResult> SendTextAsync(string content);

        /// <summary>
        /// 发送Markdown消息
        /// </summary>
        /// <param name="markdown">Markdown内容</param>
        /// <returns>发送结果</returns>
        Task<SendResult> SendMarkdownAsync(string markdown);

        /// <summary>
        /// 发送文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>发送结果</returns>
        Task<SendResult> SendFileAsync(string filePath);
    }
}

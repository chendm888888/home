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
* 文 件 名：WeWorkManager.cs
* 模块名称：企业微信管理器
* 功能说明：管理企业微信发送器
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
using System.Collections.Generic;
using System.Linq;

namespace CDMClaw.Core.WeWork
{
    /// <summary>
    /// 企业微信机器人配置
    /// </summary>
    public class WeWorkConfig
    {
        /// <summary>
        /// 机器人名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Webhook URL
        /// </summary>
        public string WebhookUrl { get; set; } = string.Empty;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; } = true;
    }

    /// <summary>
    /// 企业微信管理器
    /// </summary>
    public class WeWorkManager
    {
        private readonly Dictionary<string, IWeWorkSender> _senders = new Dictionary<string, IWeWorkSender>();
        private string _defaultSenderName = string.Empty;

        /*******************************************************************************
        * 函数名称：LoadFromConfiguration
        * 函数描述：从配置加载企业微信发送器
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           configs - 配置列表
        *           defaultSender - 默认发送器名称
        * 返回结果：void
        ******************************************************************************/
        public void LoadFromConfiguration(List<WeWorkConfig> configs, string defaultSender = "")
        {
            _senders.Clear();
            _defaultSenderName = defaultSender;

            if (configs == null)
            {
                return;
            }

            foreach (var config in configs.Where(c => c.Enabled))
            {
                try
                {
                    var sender = new WeWorkRobotSender(config.WebhookUrl);
                    _senders[config.Name] = sender;
                    Console.WriteLine($"已加载企业微信发送器: {config.Name}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"加载企业微信发送器失败 [{config.Name}]: {ex.Message}");
                }
            }
        }

        /*******************************************************************************
        * 函数名称：GetSender
        * 函数描述：获取指定名称的发送器
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           name - 发送器名称
        * 返回结果：IWeWorkSender - 发送器实例，未找到返回null
        ******************************************************************************/
        public IWeWorkSender? GetSender(string name)
        {
            return _senders.TryGetValue(name, out var sender) ? sender : null;
        }

        /*******************************************************************************
        * 函数名称：GetDefaultSender
        * 函数描述：获取默认发送器
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：IWeWorkSender - 默认发送器实例，未找到返回null
        ******************************************************************************/
        public IWeWorkSender? GetDefaultSender()
        {
            if (!string.IsNullOrEmpty(_defaultSenderName) && _senders.ContainsKey(_defaultSenderName))
            {
                return _senders[_defaultSenderName];
            }

            return _senders.Values.FirstOrDefault();
        }

        /*******************************************************************************
        * 函数名称：SendTextAsync
        * 函数描述：发送文本消息
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           message - 消息内容
        *           senderName - 发送器名称，为空使用默认
        * 返回结果：Task<SendResult> - 发送结果
        ******************************************************************************/
        public async Task<SendResult> SendTextAsync(string message, string? senderName = null)
        {
            var sender = string.IsNullOrEmpty(senderName) ? GetDefaultSender() : GetSender(senderName);
            if (sender == null)
            {
                return new SendResult
                {
                    Success = false,
                    ErrorMessage = $"未找到企业微信发送器: {senderName ?? "默认"}"
                };
            }

            return await sender.SendTextAsync(message);
        }

        /*******************************************************************************
        * 函数名称：SendMarkdownAsync
        * 函数描述：发送Markdown消息
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           markdown - Markdown内容
        *           senderName - 发送器名称，为空使用默认
        * 返回结果：Task<SendResult> - 发送结果
        ******************************************************************************/
        public async Task<SendResult> SendMarkdownAsync(string markdown, string? senderName = null)
        {
            var sender = string.IsNullOrEmpty(senderName) ? GetDefaultSender() : GetSender(senderName);
            if (sender == null)
            {
                return new SendResult
                {
                    Success = false,
                    ErrorMessage = $"未找到企业微信发送器: {senderName ?? "默认"}"
                };
            }

            return await sender.SendMarkdownAsync(markdown);
        }
    }
}

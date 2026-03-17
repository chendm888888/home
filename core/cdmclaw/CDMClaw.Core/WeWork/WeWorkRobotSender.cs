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
* 文 件 名：WeWorkRobotSender.cs
* 模块名称：企业微信机器人发送器
* 功能说明：通过企业微信机器人Webhook发送消息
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
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CDMClaw.Core.WeWork
{
    /// <summary>
    /// 企业微信机器人消息请求
    /// </summary>
    internal class WeWorkMessageRequest
    {
        public string MsgType { get; set; } = string.Empty;

        // 文本消息
        public WeWorkTextMessage? Text { get; set; }

        // Markdown消息
        public WeWorkMarkdownMessage? Markdown { get; set; }
    }

    internal class WeWorkTextMessage
    {
        public string Content { get; set; } = string.Empty;
        public bool Mentioned_list { get; set; }
    }

    internal class WeWorkMarkdownMessage
    {
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// 企业微信API响应
    /// </summary>
    internal class WeWorkApiResponse
    {
        public int ErrCode { get; set; }
        public string ErrMsg { get; set; } = string.Empty;
    }

    /// <summary>
    /// 企业微信机器人发送器
    /// </summary>
    public class WeWorkRobotSender : IWeWorkSender
    {
        private readonly string _webhookUrl;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="webhookUrl">企业微信机器人Webhook地址</param>
        public WeWorkRobotSender(string webhookUrl)
        {
            _webhookUrl = webhookUrl ?? throw new ArgumentNullException(nameof(webhookUrl));
            _httpClient = new HttpClient();
        }

        /*******************************************************************************
        * 函数名称：SendTextAsync
        * 函数描述：发送文本消息
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           content - 文本内容
        * 返回结果：Task<SendResult> - 发送结果
        *******************************************************************************/
        public async Task<SendResult> SendTextAsync(string content)
        {
            try
            {
                var request = new WeWorkMessageRequest
                {
                    MsgType = "text",
                    Text = new WeWorkTextMessage
                    {
                        Content = content
                    }
                };

                return await SendMessageAsync(request);
            }
            catch (Exception ex)
            {
                return new SendResult
                {
                    Success = false,
                    ErrorMessage = $"发送文本消息异常: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：SendMarkdownAsync
        * 函数描述：发送Markdown消息
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           markdown - Markdown内容
        * 返回结果：Task<SendResult> - 发送结果
        *******************************************************************************/
        public async Task<SendResult> SendMarkdownAsync(string markdown)
        {
            try
            {
                var request = new WeWorkMessageRequest
                {
                    MsgType = "markdown",
                    Markdown = new WeWorkMarkdownMessage
                    {
                        Content = markdown
                    }
                };

                return await SendMessageAsync(request);
            }
            catch (Exception ex)
            {
                return new SendResult
                {
                    Success = false,
                    ErrorMessage = $"发送Markdown消息异常: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：SendFileAsync
        * 函数描述：发送文件（机器人接口不支持直接发文件，返回提示）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           filePath - 文件路径
        * 返回结果：Task<SendResult> - 发送结果
        *******************************************************************************/
        public async Task<SendResult> SendFileAsync(string filePath)
        {
            // 企业微信机器人Webhook接口不支持直接上传文件
            // 返回提示信息
            return await Task.FromResult(new SendResult
            {
                Success = false,
                ErrorMessage = "企业微信机器人Webhook不支持直接发送文件，请先上传文件服务器后发送链接"
            });
        }

        /*******************************************************************************
        * 函数名称：SendMessageAsync
        * 函数描述：发送消息到企业微信API
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           request - 消息请求
        * 返回结果：Task<SendResult> - 发送结果
        ******************************************************************************/
        private async Task<SendResult> SendMessageAsync(WeWorkMessageRequest request)
        {
            try
            {
                string json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_webhookUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<WeWorkApiResponse>(responseBody);
                if (apiResponse?.ErrCode == 0)
                {
                    return new SendResult
                    {
                        Success = true,
                        MessageId = DateTime.Now.Ticks.ToString()
                    };
                }
                else
                {
                    return new SendResult
                    {
                        Success = false,
                        ErrorMessage = $"发送失败: {apiResponse?.ErrMsg ?? "未知错误"} (ErrCode: {apiResponse?.ErrCode})"
                    };
                }
            }
            catch (Exception ex)
            {
                return new SendResult
                {
                    Success = false,
                    ErrorMessage = $"发送消息异常: {ex.Message}"
                };
            }
        }
    }
}

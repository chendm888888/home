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
* 文 件 名：ClaudeAgent.cs
* 模块名称：Claude AI Agent 实现
* 功能说明：实现与 Anthropic Claude API 的交互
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
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// Claude API 请求模型
    /// </summary>
    internal class ClaudeRequest
    {
        public string Model { get; set; } = string.Empty;
        public int MaxTokens { get; set; }
        public double Temperature { get; set; }
        public List<ClaudeMessage> Messages { get; set; } = new List<ClaudeMessage>();
    }

    /// <summary>
    /// Claude 消息
    /// </summary>
    internal class ClaudeMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Claude API 响应
    /// </summary>
    internal class ClaudeResponse
    {
        public ClaudeContent[]? Content { get; set; }
        public ClaudeUsage? Usage { get; set; }
    }

    /// <summary>
    /// Claude 内容
    /// </summary>
    internal class ClaudeContent
    {
        public string Type { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    /// <summary>
    /// Claude 使用量
    /// </summary>
    internal class ClaudeUsage
    {
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
    }

    /// <summary>
    /// Claude AI Agent 实现
    /// </summary>
    public class ClaudeAgent : IAIAgent
    {
        private readonly AgentConfig _config;
        private readonly HttpClient _httpClient;

        public string Name => _config.Name;
        public string AgentType => "Claude";

        public ClaudeAgent(AgentConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _config.ApiKey);
            _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
            // AI 2026-03-12: content-type 是内容头，不应添加到 DefaultRequestHeaders
            // content-type 会在 StringContent 构造时自动设置
        }

        /*******************************************************************************
        * 函数名称：SendMessageAsync
        * 函数描述：发送消息到 Claude API
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           message - 用户消息
        *           context - 上下文信息
        * 返回结果：Task<AIAgentResponse> - AI响应结果
        *******************************************************************************/
        public async Task<AIAgentResponse> SendMessageAsync(string message, string? context = null)
        {
            try
            {
                var request = new ClaudeRequest
                {
                    Model = _config.Model,
                    MaxTokens = _config.MaxTokens,
                    Temperature = _config.Temperature,
                    Messages = new List<ClaudeMessage>()
                };

                // 添加上下文
                if (!string.IsNullOrEmpty(context))
                {
                    request.Messages.Add(new ClaudeMessage
                    {
                        Role = "user",
                        Content = $"上下文信息:\n{context}\n\n"
                    });
                }

                // 添加用户消息
                request.Messages.Add(new ClaudeMessage
                {
                    Role = "user",
                    Content = message
                });

                string json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_config.ApiEndpoint, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = $"API 调用失败: {response.StatusCode} - {responseBody}"
                    };
                }

                var claudeResponse = JsonSerializer.Deserialize<ClaudeResponse>(responseBody);
                if (claudeResponse?.Content == null || claudeResponse.Content.Length == 0)
                {
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = "API 返回空响应"
                    };
                }

                string assistantMessage = claudeResponse.Content[0].Text;
                int totalTokens = claudeResponse.Usage?.InputTokens + claudeResponse.Usage?.OutputTokens ?? 0;

                return new AIAgentResponse
                {
                    Content = assistantMessage,
                    Success = true,
                    TotalTokens = totalTokens
                };
            }
            catch (Exception ex)
            {
                return new AIAgentResponse
                {
                    Success = false,
                    ErrorMessage = $"发送消息异常: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：TestConnectionAsync
        * 函数描述：测试与 Claude API 的连接
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task<bool> - 是否连接成功
        *******************************************************************************/
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await SendMessageAsync("测试连接", "这是一次连接测试");
                return response.Success;
            }
            catch
            {
                return false;
            }
        }

        /*******************************************************************************
        * 函数名称：GetModelInfo
        * 函数描述：获取模型信息
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：string - 模型信息
        *******************************************************************************/
        public string GetModelInfo()
        {
            return $"Claude Agent - Model: {_config.Model}, MaxTokens: {_config.MaxTokens}";
        }
    }
}

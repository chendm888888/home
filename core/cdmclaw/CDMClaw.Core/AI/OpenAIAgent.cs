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
* 文 件 名：OpenAIAgent.cs
* 模块名称：OpenAI Agent 实现
* 功能说明：实现与 OpenAI GPT API 的交互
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
    /// OpenAI API 请求模型
    /// </summary>
    internal class OpenAIRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<OpenAIMessage> Messages { get; set; } = new List<OpenAIMessage>();
        public double Temperature { get; set; }
        public int MaxTokens { get; set; }
    }

    /// <summary>
    /// OpenAI 消息
    /// </summary>
    internal class OpenAIMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// OpenAI API 响应
    /// </summary>
    internal class OpenAIResponse
    {
        public OpenAIChoice[]? Choices { get; set; }
        public OpenAIUsage? Usage { get; set; }
    }

    /// <summary>
    /// OpenAI 选择
    /// </summary>
    internal class OpenAIChoice
    {
        public OpenAIMessage? Message { get; set; }
    }

    /// <summary>
    /// OpenAI 使用量
    /// </summary>
    internal class OpenAIUsage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
    }

    /// <summary>
    /// OpenAI Agent 实现
    /// </summary>
    public class OpenAIAgent : IAIAgent
    {
        private readonly AgentConfig _config;
        private readonly HttpClient _httpClient;

        public string Name => _config.Name;
        public string AgentType => "OpenAI";

        public OpenAIAgent(AgentConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_config.ApiKey}");
        }

        /*******************************************************************************
        * 函数名称：SendMessageAsync
        * 函数描述：发送消息到 OpenAI API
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
                var request = new OpenAIRequest
                {
                    Model = _config.Model,
                    Temperature = _config.Temperature,
                    MaxTokens = _config.MaxTokens,
                    Messages = new List<OpenAIMessage>()
                };

                // 添加上下文
                if (!string.IsNullOrEmpty(context))
                {
                    request.Messages.Add(new OpenAIMessage
                    {
                        Role = "system",
                        Content = $"上下文信息:\n{context}"
                    });
                }

                // 添加用户消息
                request.Messages.Add(new OpenAIMessage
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

                var openaiResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseBody);
                if (openaiResponse?.Choices == null || openaiResponse.Choices.Length == 0)
                {
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = "API 返回空响应"
                    };
                }

                string assistantMessage = openaiResponse.Choices[0].Message?.Content ?? string.Empty;
                int totalTokens = openaiResponse.Usage?.PromptTokens + openaiResponse.Usage?.CompletionTokens ?? 0;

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
        * 函数描述：测试与 OpenAI API 的连接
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
            return $"OpenAI Agent - Model: {_config.Model}, MaxTokens: {_config.MaxTokens}";
        }
    }
}

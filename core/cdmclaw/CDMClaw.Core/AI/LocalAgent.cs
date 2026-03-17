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
* 文 件 名：LocalAgent.cs
* 模块名称：本地AI Agent 实现
* 功能说明：实现与本地模型的交互（如Ollama等）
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
    /// Ollama API 请求模型
    /// </summary>
    internal class OllamaRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<OllamaMessage> Messages { get; set; } = new List<OllamaMessage>();
        public int NumPredict { get; set; }
        public double Temperature { get; set; }
    }

    /// <summary>
    /// Ollama 消息
    /// </summary>
    internal class OllamaMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// Ollama API 响应
    /// </summary>
    internal class OllamaResponse
    {
        public OllamaMessage? Message { get; set; }
        public bool Done { get; set; }
    }

    /// <summary>
    /// 本地 AI Agent 实现
    /// </summary>
    public class LocalAgent : IAIAgent
    {
        private readonly AgentConfig _config;
        private readonly HttpClient _httpClient;

        public string Name => _config.Name;
        public string AgentType => "Local";

        public LocalAgent(AgentConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = new HttpClient();
        }

        /*******************************************************************************
        * 函数名称：SendMessageAsync
        * 函数描述：发送消息到本地模型API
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
                var request = new OllamaRequest
                {
                    Model = _config.Model,
                    Temperature = _config.Temperature,
                    NumPredict = _config.MaxTokens,
                    Messages = new List<OllamaMessage>()
                };

                // 添加上下文
                if (!string.IsNullOrEmpty(context))
                {
                    request.Messages.Add(new OllamaMessage
                    {
                        Role = "system",
                        Content = $"上下文信息:\n{context}"
                    });
                }

                // 添加用户消息
                request.Messages.Add(new OllamaMessage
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

                var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseBody);
                if (ollamaResponse?.Message == null)
                {
                    return new AIAgentResponse
                    {
                        Success = false,
                        ErrorMessage = "API 返回空响应"
                    };
                }

                return new AIAgentResponse
                {
                    Content = ollamaResponse.Message.Content,
                    Success = true,
                    TotalTokens = 0 // Ollama 不直接返回 token 数量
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
        * 函数描述：测试与本地模型的连接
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
            return $"Local Agent - Model: {_config.Model}, Endpoint: {_config.ApiEndpoint}";
        }
    }
}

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
* 文 件 名：AgentManager.cs
* 模块名称：AI Agent 管理器
* 功能说明：管理多个AI Agent实例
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
using System.Threading.Tasks;

namespace CDMClaw.Core.AI
{
    /// <summary>
    /// AI Agent 管理器
    /// </summary>
    public class AgentManager
    {
        private readonly Dictionary<string, IAIAgent> _agents = new Dictionary<string, IAIAgent>();
        private string _defaultAgentName = string.Empty;

        /// <summary>
        /// 已加载的Agent数量
        /// </summary>
        public int AgentCount => _agents.Count;

        /// <summary>
        /// 从配置加载Agents
        /// </summary>
        /// <param name="config">Agent配置</param>
        public void LoadFromConfiguration(AgentConfiguration config)
        {
            if (config == null || config.Agents == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            _agents.Clear();
            _defaultAgentName = config.DefaultAgent;

            foreach (var agentConfig in config.Agents.Where(a => a.Enabled))
            {
                IAIAgent? agent = CreateAgent(agentConfig);
                if (agent != null)
                {
                    _agents[agentConfig.Name] = agent;
                    Console.WriteLine($"已加载 AI Agent: {agentConfig.Name} ({agent.AgentType})");
                }
            }
        }

        /*******************************************************************************
        * 函数名称：CreateAgent
        * 函数描述：根据配置创建Agent实例
        * 开发人员：AI Assistant
        * 修改日期：2026-03-10
        *
        * 参数说明：
        *           config - Agent配置
        * 返回结果：IAIAgent - Agent实例，失败返回null
        *******************************************************************************/
        private IAIAgent? CreateAgent(AgentConfig config)
        {
            try
            {
                switch (config.Type.ToLower())
                {
                    case "claude":
                        return new ClaudeAgent(config);
                    case "openai":
                        return new OpenAIAgent(config);
                    case "local":
                        return new LocalAgent(config);
                    case "codebuddycli":
                    case "codebuddy-cli":
                    case "codebuddy":
                        return new CodebuddyCliAgent(config);
                    case "qodercli":
                    case "qoder-cli":
                    case "qoder":
                        return new QoderCliAgent(config);
                    default:
                        Console.WriteLine($"不支持的Agent类型: {config.Type}");
                        return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"创建 Agent 失败 [{config.Name}]: {ex.Message}");
                return null;
            }
        }

        /*******************************************************************************
        * 函数名称：GetAgent
        * 函数描述：获取指定名称的Agent
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           name - Agent名称
        * 返回结果：IAIAgent - Agent实例，未找到返回null
        *******************************************************************************/
        public IAIAgent? GetAgent(string name)
        {
            return _agents.TryGetValue(name, out var agent) ? agent : null;
        }

        /*******************************************************************************
        * 函数名称：GetDefaultAgent
        * 函数描述：获取默认Agent
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：IAIAgent - 默认Agent实例，未找到返回null
        *******************************************************************************/
        public IAIAgent? GetDefaultAgent()
        {
            if (!string.IsNullOrEmpty(_defaultAgentName) && _agents.ContainsKey(_defaultAgentName))
            {
                return _agents[_defaultAgentName];
            }

            // 如果没有配置默认Agent，返回第一个可用的
            return _agents.Values.FirstOrDefault();
        }

        /*******************************************************************************
        * 函数名称：GetAllAgents
        * 函数描述：获取所有已加载的Agent
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：IEnumerable<IAIAgent> - 所有Agent集合
        ******************************************************************************/
        public IEnumerable<IAIAgent> GetAllAgents()
        {
            return _agents.Values;
        }

        /*******************************************************************************
        * 函数名称：SendMessageAsync
        * 函数描述：使用指定Agent发送消息
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           agentName - Agent名称
        *           message - 消息内容
        *           context - 上下文信息
        *           onProgress - 进度回调函数，参数为当前输出的内容片段
        * 返回结果：Task<AIAgentResponse> - AI响应
        *******************************************************************************/
        public async Task<AIAgentResponse> SendMessageAsync(string agentName, string message,
            string? context = null, Action<string>? onProgress = null)
        {
            var agent = GetAgent(agentName);
            if (agent == null)
            {
                return new AIAgentResponse
                {
                    Success = false,
                    ErrorMessage = $"未找到 Agent: {agentName}"
                };
            }

            // AI 2026-03-11: 发送Agent信息到进度回调
            onProgress?.Invoke($"正在使用 Agent: {agent.Name} ({agent.AgentType})" + Environment.NewLine);
            onProgress?.Invoke($"开始处理请求..." + Environment.NewLine);

            // AI 2026-03-11: 调用Agent处理消息
            var response = await agent.SendMessageAsync(message, context);

            // AI 2026-03-11: 发送结果信息到进度回调
            if (response.Success)
            {
                onProgress?.Invoke($"生成完成 ({response.Content.Length} 字符)" + Environment.NewLine);
                onProgress?.Invoke(response.Content + Environment.NewLine);
            }
            else
            {
                onProgress?.Invoke($"处理失败: {response.ErrorMessage}" + Environment.NewLine);
            }

            return response;
        }

        /*******************************************************************************
        * 函数名称：SendMessageToDefaultAsync
        * 函数描述：使用默认Agent发送消息
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           message - 消息内容
        *           context - 上下文信息
        *           onProgress - 进度回调函数，参数为当前输出的内容片段
        * 返回结果：Task<AIAgentResponse> - AI响应
        *******************************************************************************/
        public async Task<AIAgentResponse> SendMessageToDefaultAsync(string message,
            string? context = null, Action<string>? onProgress = null)
        {
            var agent = GetDefaultAgent();
            if (agent == null)
            {
                return new AIAgentResponse
                {
                    Success = false,
                    ErrorMessage = "未找到可用的 Agent"
                };
            }

            // AI 2026-03-11: 发送Agent信息到进度回调
            onProgress?.Invoke($"正在使用默认 Agent: {agent.Name} ({agent.AgentType})" + Environment.NewLine);
            onProgress?.Invoke($"开始处理请求..." + Environment.NewLine);

            // AI 2026-03-11: 调用Agent处理消息
            var response = await agent.SendMessageAsync(message, context);

            // AI 2026-03-11: 发送结果信息到进度回调
            if (response.Success)
            {
                onProgress?.Invoke($"生成完成 ({response.Content.Length} 字符)" + Environment.NewLine);
                onProgress?.Invoke(response.Content + Environment.NewLine);
            }
            else
            {
                onProgress?.Invoke($"处理失败: {response.ErrorMessage}" + Environment.NewLine);
            }

            return response;
        }

        /*******************************************************************************
        * 函数名称：TestAllConnectionsAsync
        * 函数描述：测试所有Agent的连接状态
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：Task<Dictionary<string, bool>> - 各Agent的连接状态
        *******************************************************************************/
        public async Task<Dictionary<string, bool>> TestAllConnectionsAsync()
        {
            var results = new Dictionary<string, bool>();

            foreach (var kvp in _agents)
            {
                try
                {
                    bool isConnected = await kvp.Value.TestConnectionAsync();
                    results[kvp.Key] = isConnected;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"测试 Agent 连接失败 [{kvp.Key}]: {ex.Message}");
                    results[kvp.Key] = false;
                }
            }

            return results;
        }
    }
}

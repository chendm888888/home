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
* 文 件 名：CDMClawApp.cs
* 模块名称：CDMClaw 主应用类
* 功能说明：整合AI、资源和通讯功能的主应用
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
using System.Threading.Tasks;
using CDMClaw.Core.AI;
using CDMClaw.Core.Resources;
using CDMClaw.Core.WeWork;

namespace CDMClaw.Core
{
    /// <summary>
    /// CDMClaw 主应用类
    /// </summary>
    public class CDMClawApp
    {
        private readonly AgentManager _agentManager;
        private readonly ResourceManager _resourceManager;
        private readonly WeWorkManager _weWorkManager;

        /// <summary>
        /// Agent管理器
        /// </summary>
        public AgentManager AgentManager => _agentManager;

        /// <summary>
        /// 资源管理器
        /// </summary>
        public ResourceManager ResourceManager => _resourceManager;

        /// <summary>
        /// 企业微信管理器
        /// </summary>
        public WeWorkManager WeWorkManager => _weWorkManager;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CDMClawApp()
        {
            _agentManager = new AgentManager();
            _resourceManager = new ResourceManager();
            _weWorkManager = new WeWorkManager();
        }

        /*******************************************************************************
        * 函数名称：InitializeAsync
        * 函数描述：初始化应用
        * 开发人员：AI Assistant
        * 修改日期：2026-03-10
        *
        * 参数说明：
        *           agentConfig - AI Agent配置
        *           weWorkConfigs - 企业微信配置列表
        *           defaultWeWork - 默认企业微信发送器
        *           testConnections - 是否测试连接，默认true
        * 返回结果：Task - 异步任务
        ******************************************************************************/
        public async Task InitializeAsync(AgentConfiguration agentConfig,
            System.Collections.Generic.List<WeWorkConfig>? weWorkConfigs = null,
            string defaultWeWork = "",
            bool testConnections = true)
        {
            // 加载AI Agent
            _agentManager.LoadFromConfiguration(agentConfig);

            // 加载企业微信
            if (weWorkConfigs != null && weWorkConfigs.Count > 0)
            {
                _weWorkManager.LoadFromConfiguration(weWorkConfigs, defaultWeWork);
            }

            // 测试连接（可选）
            if (testConnections)
            {
                Console.WriteLine("\n正在测试 AI Agent 连接...");
                var connectionResults = await _agentManager.TestAllConnectionsAsync();
                foreach (var kvp in connectionResults)
                {
                    Console.WriteLine($"  {kvp.Key}: {(kvp.Value ? "✓ 连接成功" : "✗ 连接失败")}");
                }
            }

            Console.WriteLine("\nCDMClaw 初始化完成！");
        }

        /*******************************************************************************
        * 函数名称：ProcessQueryAsync
        * 函数描述：处理用户查询（结合AI、资源和消息发送）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           query - 用户查询
        *           agentName - 使用的Agent名称，为空使用默认
        *           sendToWeWork - 是否发送结果到企业微信
        * 返回结果：Task<string> - AI响应结果
        ******************************************************************************/
        public async Task<string> ProcessQueryAsync(string query, string? agentName = null, bool sendToWeWork = false)
        {
            // 获取AI响应
            AIAgentResponse response;
            if (string.IsNullOrEmpty(agentName))
            {
                response = await _agentManager.SendMessageToDefaultAsync(query);
            }
            else
            {
                response = await _agentManager.SendMessageAsync(agentName, query);
            }

            if (!response.Success)
            {
                string error = $"AI处理失败: {response.ErrorMessage}";
                Console.WriteLine(error);
                return error;
            }

            string result = response.Content;

            // 发送到企业微信
            if (sendToWeWork)
            {
                try
                {
                    var sendResult = await _weWorkManager.SendTextAsync(result);
                    if (!sendResult.Success)
                    {
                        Console.WriteLine($"发送企业微信失败: {sendResult.ErrorMessage}");
                    }
                    else
                    {
                        Console.WriteLine("已发送结果到企业微信");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发送企业微信异常: {ex.Message}");
                }
            }

            return result;
        }

        /*******************************************************************************
        * 函数名称：ProcessResourceQueryAsync
        * 函数描述：处理涉及资源的查询（先读取资源，再让AI处理）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           resourcePath - 资源路径
        *           query - 用户查询
        *           agentName - 使用的Agent名称
        * 返回结果：Task<string> - AI响应结果
        ******************************************************************************/
        public async Task<string> ProcessResourceQueryAsync(string resourcePath, string query, string? agentName = null)
        {
            // 读取资源
            var resourceResult = await _resourceManager.ReadResourceAsync(resourcePath);
            if (!resourceResult.Success)
            {
                return $"读取资源失败: {resourceResult.ErrorMessage}";
            }

            // 构建上下文
            string context = $"资源内容:\n{resourceResult.Content}";

            // 发送给AI处理
            AIAgentResponse response;
            if (string.IsNullOrEmpty(agentName))
            {
                response = await _agentManager.SendMessageToDefaultAsync(query, context);
            }
            else
            {
                response = await _agentManager.SendMessageAsync(agentName, query, context);
            }

            return response.Success ? response.Content : $"AI处理失败: {response.ErrorMessage}";
        }

        /*******************************************************************************
        * 函数名称：ProcessQueryWithCallbackAsync
        * 函数描述：处理用户查询，支持流式输出回调
        * 开发人员：AI Assistant
        * 修改日期：2026-03-11
        *
        * 参数说明：
        *           query - 用户查询
        *           agentName - 使用的Agent名称，为空使用默认
        *           onProgress - 进度回调函数，参数为当前输出的内容片段
        *           sendToWeWork - 是否发送结果到企业微信
        * 返回结果：Task<string> - AI响应结果
        *******************************************************************************/
        public async Task<string> ProcessQueryWithCallbackAsync(string query, string? agentName = null,
            Action<string>? onProgress = null, bool sendToWeWork = false)
        {
            // 获取AI响应
            AIAgentResponse response;
            if (string.IsNullOrEmpty(agentName))
            {
                response = await _agentManager.SendMessageToDefaultAsync(query, null, onProgress);
            }
            else
            {
                response = await _agentManager.SendMessageAsync(agentName, query, null, onProgress);
            }

            if (!response.Success)
            {
                string error = $"AI处理失败: {response.ErrorMessage}";
                return error;
            }

            string result = response.Content;

            // 发送到企业微信
            if (sendToWeWork)
            {
                try
                {
                    var sendResult = await _weWorkManager.SendTextAsync(result);
                    if (!sendResult.Success)
                    {
                        Console.WriteLine($"发送企业微信失败: {sendResult.ErrorMessage}");
                    }
                    else
                    {
                        Console.WriteLine("已发送结果到企业微信");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发送企业微信异常: {ex.Message}");
                }
            }

            return result;
        }
    }
}

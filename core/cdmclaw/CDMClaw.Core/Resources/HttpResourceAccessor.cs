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
* 文 件 名：HttpResourceAccessor.cs
* 模块名称：HTTP资源访问器
* 功能说明：实现远程HTTP资源的访问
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
using System.Threading.Tasks;

namespace CDMClaw.Core.Resources
{
    /// <summary>
    /// HTTP资源访问器
    /// </summary>
    public class HttpResourceAccessor : IResourceAccessor
    {
        private readonly HttpClient _httpClient;

        public string Name => "HTTP";
        public string ResourceType => "http";

        public HttpResourceAccessor()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /*******************************************************************************
        * 函数名称：ReadAsync
        * 函数描述：通过HTTP读取远程资源
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - URL地址
        * 返回结果：Task<ResourceResult> - HTTP响应内容
        *******************************************************************************/
        public async Task<ResourceResult> ReadAsync(string path)
        {
            try
            {
                var response = await _httpClient.GetAsync(path);
                string content = await response.Content.ReadAsStringAsync();

                return new ResourceResult
                {
                    Success = response.IsSuccessStatusCode,
                    Content = content,
                    ErrorMessage = response.IsSuccessStatusCode ? "" : $"HTTP {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"HTTP请求失败: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：WriteAsync
        * 函数描述：通过HTTP POST发送数据
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - URL地址
        *           content - POST内容
        * 返回结果：Task<ResourceResult> - HTTP响应结果
        *******************************************************************************/
        public async Task<ResourceResult> WriteAsync(string path, string content)
        {
            try
            {
                var response = await _httpClient.PostAsync(path, new StringContent(content));
                string responseContent = await response.Content.ReadAsStringAsync();

                return new ResourceResult
                {
                    Success = response.IsSuccessStatusCode,
                    Content = responseContent,
                    ErrorMessage = response.IsSuccessStatusCode ? "" : $"HTTP {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"HTTP POST失败: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：ExistsAsync
        * 函数描述：通过HEAD请求检查资源是否存在
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - URL地址
        * 返回结果：Task<bool> - 是否存在
        *******************************************************************************/
        public async Task<bool> ExistsAsync(string path)
        {
            try
            {
                var response = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, path));
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /*******************************************************************************
        * 函数名称：ListAsync
        * 函数描述：HTTP资源不支持列表操作
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - URL地址
        * 返回结果：Task<ResourceResult[]> - 不支持
        *******************************************************************************/
        public Task<ResourceResult[]> ListAsync(string path)
        {
            return Task.FromResult(new[]
            {
                new ResourceResult
                {
                    Success = false,
                    ErrorMessage = "HTTP资源不支持列表操作"
                }
            });
        }
    }
}

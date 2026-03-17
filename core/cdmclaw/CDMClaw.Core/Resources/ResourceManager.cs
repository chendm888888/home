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
* 文 件 名：ResourceManager.cs
* 模块名称：资源管理器
* 功能说明：统一管理各类资源访问器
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

namespace CDMClaw.Core.Resources
{
    /// <summary>
    /// 资源管理器
    /// </summary>
    public class ResourceManager
    {
        private readonly Dictionary<string, IResourceAccessor> _accessors = new Dictionary<string, IResourceAccessor>();

        public ResourceManager()
        {
            // 注册默认资源访问器
            RegisterAccessor(new FileResourceAccessor());
            RegisterAccessor(new HttpResourceAccessor());
            RegisterAccessor(new ShellCommandAccessor());
        }

        /*******************************************************************************
        * 函数名称：RegisterAccessor
        * 函数描述：注册资源访问器
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           accessor - 资源访问器实例
        * 返回结果：void
        ******************************************************************************/
        public void RegisterAccessor(IResourceAccessor accessor)
        {
            if (accessor == null)
            {
                throw new ArgumentNullException(nameof(accessor));
            }

            string key = accessor.ResourceType.ToLower();
            _accessors[key] = accessor;
            Console.WriteLine($"已注册资源访问器: {accessor.Name} ({accessor.ResourceType})");
        }

        /*******************************************************************************
        * 函数名称：GetAccessor
        * 函数描述：获取指定类型的资源访问器
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           resourceType - 资源类型（file、http、shell等）
        * 返回结果：IResourceAccessor - 资源访问器，未找到返回null
        ******************************************************************************/
        public IResourceAccessor? GetAccessor(string resourceType)
        {
            string key = resourceType.ToLower();
            return _accessors.TryGetValue(key, out var accessor) ? accessor : null;
        }

        /*******************************************************************************
        * 函数名称：ReadResourceAsync
        * 函数描述：读取资源（自动识别资源类型）
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 资源路径（支持文件路径和HTTP URL）
        * 返回结果：Task<ResourceResult> - 资源内容
        ******************************************************************************/
        public async Task<ResourceResult> ReadResourceAsync(string path)
        {
            // 自动识别资源类型
            IResourceAccessor? accessor = DetectAccessorType(path);
            if (accessor == null)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"不支持的资源路径: {path}"
                };
            }

            return await accessor.ReadAsync(path);
        }

        /*******************************************************************************
        * 函数名称：WriteResourceAsync
        * 函数描述：写入资源
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 资源路径
        *           content - 内容
        * 返回结果：Task<ResourceResult> - 写入结果
        ******************************************************************************/
        public async Task<ResourceResult> WriteResourceAsync(string path, string content)
        {
            IResourceAccessor? accessor = DetectAccessorType(path);
            if (accessor == null)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"不支持的资源路径: {path}"
                };
            }

            return await accessor.WriteAsync(path, content);
        }

        /*******************************************************************************
        * 函数名称：ExecuteCommandAsync
        * 函数描述：执行Shell命令
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           command - 命令
        *           timeout - 超时时间（秒）
        * 返回结果：Task<ResourceResult> - 执行结果
        ******************************************************************************/
        public async Task<ResourceResult> ExecuteCommandAsync(string command, int timeout = 60)
        {
            var shellAccessor = GetAccessor("shell");
            if (shellAccessor is ShellCommandAccessor accessor)
            {
                return await accessor.ExecuteCommandAsync(command, timeout);
            }

            return new ResourceResult
            {
                Success = false,
                ErrorMessage = "Shell访问器不可用"
            };
        }

        /*******************************************************************************
        * 函数名称：DetectAccessorType
        * 函数描述：根据路径检测资源类型
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 资源路径
        * 返回结果：IResourceAccessor - 对应的资源访问器
        ******************************************************************************/
        private IResourceAccessor? DetectAccessorType(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            // 检测HTTP/HTTPS
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return GetAccessor("http");
            }

            // 默认为文件系统
            return GetAccessor("file");
        }

        /*******************************************************************************
        * 函数名称：ListAccessors
        * 函数描述：列出所有已注册的资源访问器
        * 开发人员：AI Assistant
        *
        * 参数说明：无
        * 返回结果：IEnumerable<IResourceAccessor> - 访问器列表
        ******************************************************************************/
        public IEnumerable<IResourceAccessor> ListAccessors()
        {
            return _accessors.Values;
        }
    }
}

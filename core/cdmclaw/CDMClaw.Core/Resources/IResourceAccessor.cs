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
* 文 件 名：IResourceAccessor.cs
* 模块名称：资源访问器接口
* 功能说明：定义本地和远程资源的访问接口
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

namespace CDMClaw.Core.Resources
{
    /// <summary>
    /// 资源访问结果
    /// </summary>
    public class ResourceResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// 资源内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 二进制数据
        /// </summary>
        public byte[]? BinaryData { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 元数据
        /// </summary>
        public System.Collections.Generic.Dictionary<string, string> Metadata { get; set; } = new System.Collections.Generic.Dictionary<string, string>();
    }

    /// <summary>
    /// 资源访问器接口
    /// </summary>
    public interface IResourceAccessor
    {
        /// <summary>
        /// 访问器名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 资源类型（file、http、database等）
        /// </summary>
        string ResourceType { get; }

        /// <summary>
        /// 读取资源
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <returns>资源内容</returns>
        Task<ResourceResult> ReadAsync(string path);

        /// <summary>
        /// 写入资源
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <param name="content">内容</param>
        /// <returns>是否成功</returns>
        Task<ResourceResult> WriteAsync(string path, string content);

        /// <summary>
        /// 检查资源是否存在
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <returns>是否存在</returns>
        Task<bool> ExistsAsync(string path);

        /// <summary>
        /// 列出资源
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <returns>资源列表</returns>
        Task<ResourceResult[]> ListAsync(string path);
    }
}

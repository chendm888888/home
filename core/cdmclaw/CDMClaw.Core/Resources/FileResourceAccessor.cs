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
* 文 件 名：FileResourceAccessor.cs
* 模块名称：文件资源访问器
* 功能说明：实现本地文件系统资源的访问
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
using System.Linq;
using System.Threading.Tasks;

namespace CDMClaw.Core.Resources
{
    /// <summary>
    /// 文件资源访问器
    /// </summary>
    public class FileResourceAccessor : IResourceAccessor
    {
        public string Name => "FileSystem";
        public string ResourceType => "file";

        /*******************************************************************************
        * 函数名称：ReadAsync
        * 函数描述：读取文件内容
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 文件路径
        * 返回结果：Task<ResourceResult> - 文件内容
        *******************************************************************************/
        public async Task<ResourceResult> ReadAsync(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new ResourceResult
                    {
                        Success = false,
                        ErrorMessage = $"文件不存在: {path}"
                    };
                }

                string content = await File.ReadAllTextAsync(path);
                var fileInfo = new FileInfo(path);

                return new ResourceResult
                {
                    Success = true,
                    Content = content,
                    Metadata = new System.Collections.Generic.Dictionary<string, string>
                    {
                        { "Path", path },
                        { "Size", fileInfo.Length.ToString() },
                        { "LastModified", fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss") },
                        { "Extension", fileInfo.Extension }
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"读取文件失败: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：WriteAsync
        * 函数描述：写入文件内容
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 文件路径
        *           content - 文件内容
        * 返回结果：Task<ResourceResult> - 写入结果
        *******************************************************************************/
        public async Task<ResourceResult> WriteAsync(string path, string content)
        {
            try
            {
                // 确保目录存在
                string? directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                await File.WriteAllTextAsync(path, content);

                return new ResourceResult
                {
                    Success = true,
                    Content = "文件写入成功"
                };
            }
            catch (Exception ex)
            {
                return new ResourceResult
                {
                    Success = false,
                    ErrorMessage = $"写入文件失败: {ex.Message}"
                };
            }
        }

        /*******************************************************************************
        * 函数名称：ExistsAsync
        * 函数描述：检查文件或目录是否存在
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 路径
        * 返回结果：Task<bool> - 是否存在
        *******************************************************************************/
        public Task<bool> ExistsAsync(string path)
        {
            bool exists = File.Exists(path) || Directory.Exists(path);
            return Task.FromResult(exists);
        }

        /*******************************************************************************
        * 函数名称：ListAsync
        * 函数描述：列出目录内容
        * 开发人员：AI Assistant
        *
        * 参数说明：
        *           path - 目录路径
        * 返回结果：Task<ResourceResult[]> - 目录内容列表
        *******************************************************************************/
        public async Task<ResourceResult[]> ListAsync(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    return new[]
                    {
                        new ResourceResult
                        {
                            Success = false,
                            ErrorMessage = $"目录不存在: {path}"
                        }
                    };
                }

                var results = new System.Collections.Generic.List<ResourceResult>();

                // 列出子目录
                foreach (var dir in Directory.GetDirectories(path))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    results.Add(new ResourceResult
                    {
                        Success = true,
                        Content = dir,
                        Metadata = new System.Collections.Generic.Dictionary<string, string>
                        {
                            { "Type", "Directory" },
                            { "Name", dirInfo.Name }
                        }
                    });
                }

                // 列出文件
                foreach (var file in Directory.GetFiles(path))
                {
                    var fileInfo = new FileInfo(file);
                    results.Add(new ResourceResult
                    {
                        Success = true,
                        Content = file,
                        Metadata = new System.Collections.Generic.Dictionary<string, string>
                        {
                            { "Type", "File" },
                            { "Name", fileInfo.Name },
                            { "Size", fileInfo.Length.ToString() }
                        }
                    });
                }

                return results.ToArray();
            }
            catch (Exception ex)
            {
                return new[]
                {
                    new ResourceResult
                    {
                        Success = false,
                        ErrorMessage = $"列出目录失败: {ex.Message}"
                    }
                };
            }
        }
    }
}

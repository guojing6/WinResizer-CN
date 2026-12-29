using System;
using System.IO;

namespace WinResizer.Configuration;

public sealed class ConfigurationReadException : IOException
{
    public ConfigurationReadException(string path, Exception innerException)
        : base($"无法读取配置文件“{path}”。", innerException)
    {
        Path = path;
    }

    public string Path { get; }
}

public sealed class ConfigurationPersistenceException : IOException
{
    public ConfigurationPersistenceException(string path, string operation, Exception innerException)
        : base($"{DescribeFailure(operation)}配置文件“{path}”。", innerException)
    {
        Path = path;
        Operation = operation;
    }

    public string Path { get; }

    public string Operation { get; }

    private static string DescribeFailure(string operation) =>
        operation switch
        {
            "write" => "无法写入",
            "create a recovery backup" => "创建恢复备份失败，无法处理",
            _ => $"{operation} 时无法处理",
        };
}

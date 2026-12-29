using System.CommandLine;
using System.IO;
using System.Linq;

namespace WinResizer.CLI.Commands
{
    public class ConfigOption : Option<FileInfo>
    {
        public ConfigOption() : base(
            aliases: new[]
            {
                "--config",
                "-c"
            },
            description: "配置文件路径；省略时使用当前配置文件。",
            parseArgument: result =>
            {
                if (result.Tokens.Count == 0)
                {
                    return null;
                }

                var filePath = result.Tokens.Single().Value;
                return new FileInfo(filePath);
            })
        {
            IsRequired = false;
            AllowMultipleArgumentsPerToken = false;
        }
    }

    public class ProfileOption : Option<string>
    {
        public ProfileOption() : base(
            aliases: new[]
            {
                "--profile",
                "-P"
            },
            description: "配置方案名称；省略时使用当前配置方案。")
        {
            IsRequired = false;
            AllowMultipleArgumentsPerToken = false;
        }
    }

    public class ProcessOption : Option<string>
    {
        public ProcessOption() : base(
            aliases: new[]
            {
                "--process",
                "-p"
            },
            description: "按进程名称筛选；省略时考虑所有进程的窗口。")
        {
            IsRequired = false;
            AllowMultipleArgumentsPerToken = false;
        }
    }

    public class TitleOption : Option<string>
    {
        public TitleOption() : base(
            aliases: new[]
            {
                "--title",
                "-t"
            },
            description: "窗口标题正则表达式筛选；省略时不应用标题筛选。")
        {
            IsRequired = false;
            AllowMultipleArgumentsPerToken = false;
        }
    }

    public class VerboseOption : Option<bool>
    {
        public VerboseOption() : base(
            aliases: new[]
            {
                "--verbose",
                "-v"
            },
            description: "显示更多详细信息。")
        {
            IsRequired = false;
            AllowMultipleArgumentsPerToken = false;
        }
    }
}

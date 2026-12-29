using System.Collections.Generic;
using System.CommandLine;
using System.Linq;
using System.Threading.Tasks;
using Spectre.Console;
using WinResizer.Base;
using WinResizer.CLI.Utils;

namespace WinResizer.CLI.Commands
{
    internal class ResizeCommand : Command
    {
        public ResizeCommand() : base("resize", "按进程和窗口标题调整窗口大小。")
        {
            var configOption = new ConfigOption();
            AddOption(configOption);
            var profileOption = new ProfileOption();
            AddOption(profileOption);
            var processOption = new ProcessOption();
            AddOption(processOption);
            var titleOption = new TitleOption();
            AddOption(titleOption);
            var verboseOption = new VerboseOption();
            AddOption(verboseOption);

            this.SetHandler((config, profile, process, title, verbose) =>
            {
                void VerboseInfo(List<WindowCmd.TargetWindow> lists)
                {
                    if (verbose)
                    {
                        Verbose(lists);
                    }
                }

                var success = WindowCmd.Resize(config?.FullName, profile, process, title, Output.Error, VerboseInfo);
                return Task.FromResult(success ? 0 : 1);
            }, configOption, profileOption, processOption, titleOption, verboseOption);
        }

        private static void Verbose(List<WindowCmd.TargetWindow> lists)
        {
            if (!lists.Any())
            {
                Output.Echo("未调整任何窗口。");
                return;
            }

            var table = new Table();
            table.AddColumn(new TableColumn("句柄"));
            table.AddColumn(new TableColumn("进程"));
            table.AddColumn(new TableColumn("标题"));
            table.AddColumn(new TableColumn("成功").Centered());
            table.AddColumn(new TableColumn("错误"));
            foreach (var item in lists)
            {
                var result = string.IsNullOrEmpty(item.Result) ? "[green]是[/]" : "[red]否[/]";
                table.AddRow(
                    Markup.Escape(item.Handle.ToString()),
                    $"[green]{Markup.Escape(item.ProcessName ?? string.Empty)}[/]",
                    Markup.Escape(item.Title ?? string.Empty),
                    result,
                    $"[red]{Markup.Escape(item.Result ?? string.Empty)}[/]");
            }

            table.Border(TableBorder.Square);
            table.Alignment(Justify.Left);
            AnsiConsole.Write(table);
        }
    }
}

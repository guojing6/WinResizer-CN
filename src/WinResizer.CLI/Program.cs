using System;
using System.CommandLine;
using System.CommandLine.Builder;
using System.CommandLine.Help;
using System.CommandLine.Parsing;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Spectre.Console;
using WinResizer.CLI.Commands;
using WinResizer.CLI.Utils;

namespace WinResizer.CLI
{
    internal static class Program
    {
        static Task<int> Main(string[] args)
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;

            var rootCommand = new RootCommand($"{nameof(WinResizer)} 命令行工具。");
            rootCommand.AddCommand(new ResizeCommand());

            var parser = new CommandLineBuilder(rootCommand)
                         .UseDefaults()
                         .UseExceptionHandler((e, _) =>
                         {
                             Output.Error(e.Message);
                         }, 1)
                         .UseHelp(ctx =>
                         {
                             ctx.HelpBuilder.CustomizeLayout(
                                 c =>
                                     BuildChineseHelpLayout(c)
                             );
                         })
                         .Build();

            return parser.InvokeAsync(args);
        }

        private static IEnumerable<HelpSectionDelegate> BuildChineseHelpLayout(HelpContext context)
        {
            yield return _ => AnsiConsole.Write(
                new FigletText(nameof(WinResizer)).LeftJustified().Color(Color.Blue));

            if (!string.IsNullOrWhiteSpace(context.Command.Description))
            {
                yield return help =>
                {
                    help.Output.WriteLine(help.Command.Description);
                    help.Output.WriteLine();
                };
            }

            yield return help =>
            {
                help.Output.WriteLine("用法：");
                help.Output.WriteLine("  " + BuildUsage(help.Command));
                help.Output.WriteLine();
            };

            if (context.Command.Subcommands.Count > 0)
            {
                yield return help =>
                {
                    help.Output.WriteLine("命令：");
                    var rows = help.Command.Subcommands
                        .Select(command => new TwoColumnHelpRow(
                            command.Name,
                            command.Description ?? string.Empty))
                        .ToList();
                    help.HelpBuilder.WriteColumns(rows, help);
                    help.Output.WriteLine();
                };
            }

            if (context.Command.Options.Count > 0)
            {
                yield return help =>
                {
                    help.Output.WriteLine("选项：");
                    var rows = help.Command.Options
                        .Select(option => new TwoColumnHelpRow(
                            HelpBuilder.Default.GetIdentifierSymbolUsageLabel(option, help),
                            DescribeOption(option)))
                        .ToList();
                    help.HelpBuilder.WriteColumns(rows, help);
                    help.Output.WriteLine();
                };
            }
        }

        private static string BuildUsage(Command command)
        {
            var names = new Stack<string>();
            for (Symbol current = command; current != null; current = current.Parents.FirstOrDefault())
            {
                names.Push(current.Name);
            }

            var usage = string.Join(" ", names);
            if (command.Subcommands.Count > 0) usage += " [命令]";
            if (command.Options.Count > 0) usage += " [选项]";
            return usage;
        }

        private static string DescribeOption(Option option)
        {
            if (option.Aliases.Contains("--help")) return "显示帮助和使用信息。";
            if (option.Aliases.Contains("--version")) return "显示版本信息。";
            return HelpBuilder.Default.GetIdentifierSymbolDescription(option);
        }
    }
}

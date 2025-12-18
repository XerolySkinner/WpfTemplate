using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.IO;
using static WpfTemplate.Apptools;

namespace WpfTemplate
{
    public partial class MainWindow
    {
        int ParseCommandLineArguments(string[] args)
        {
            Option<DirectoryInfo> directoryOption = new("--database")
            {
                Description = "数据库位置",
                Arity = ArgumentArity.ZeroOrOne
            };

            // 添加无命令头参数
            Argument<DirectoryInfo> folderArgument = new("folder")
            {
                Description = "数据库文件夹路径",
                Arity = ArgumentArity.ZeroOrOne
            };

            RootCommand rootCommand = new(ProjectName);
            rootCommand.Options.Add(directoryOption);
            rootCommand.Arguments.Add(folderArgument);  // 添加无命令头参数

            ParseResult parseResult = rootCommand.Parse(args);

            // 设置默认值

            // 先检查无命令头参数（paradisu.exe 文件夹路径）
            if (parseResult.GetValue(folderArgument) is DirectoryInfo folderArg)
            {
                if (folderArg.Exists)
                {
                    Console.WriteLine($"目录设置为: ");
                }
                else
                {
                    Console.WriteLine($"错误: 目录不可达: {folderArg.FullName}");
                    Console.WriteLine($"使用默认位置: ");
                }
            }
            // 再检查有命令头参数（paradisu.exe --database 文件夹路径）
            else if (parseResult.GetValue(directoryOption) is DirectoryInfo parsedDirectory)
            {
                if (parsedDirectory.Exists)
                {
                    Console.WriteLine($"目录设置为: ");
                }
                else
                {
                    Console.WriteLine($"错误: 目录不可达: {parsedDirectory.FullName}");
                    Console.WriteLine($"使用默认位置: ");
                }
            }
            else
            {
                Console.WriteLine($"使用默认目录: ");
            }

            // 如果有解析错误才返回1
            if (parseResult.Errors.Count > 0)
            {
                foreach (ParseError parseError in parseResult.Errors)
                {
                    Console.WriteLine(parseError.Message);
                }
                return 1;
            }

            return 0;
        }
    }
}

using AutoUpdaterDotNET;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static Ramitta.lib.Basic;
using static WpfTemplate.Apptools;

namespace WpfTemplate
{
    public partial class MainWindow : Window
    {
        
        public MainWindow(StartupEventArgs e)
        {
            //  初始化
            AutoUpdater.Start($"http://{ShelterServer}:7000/{ProjectName}_App/autoupdater.xml");                //  更新
            InitializeComponent();                                                                              //  初始化组件
            var version = Assembly.GetExecutingAssembly().GetName().Version;                                    //  获取版本信息
            this.Title = $"{Title} v{version?.Major}.{version?.Minor}.{version?.Build}.{version?.Revision}";    //  设置窗口标题

            //转码
            ParseCommandLineArguments(e.Args);

            //  Mainsystem
            this.Loaded += Window_Loaded;
            this.Closed += Window_Closed;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            spyinfo("启动");
        }
        private void Window_Closed(object? sender, EventArgs e)
        {
            spyinfo("关闭");
        }

    }
}
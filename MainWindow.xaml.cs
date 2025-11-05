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
using AutoUpdaterDotNET;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using static Ramitta.lib.Basic;

namespace WpfTemplate
{
    public partial class MainWindow : Window
    {
        public const string ProjectName = "$projectname$";
        public const string ShelterServer = "192.168.1.102";
        public MainWindow(StartupEventArgs e)
        {
            //  初始化
            AutoUpdater.Start($"http://{ShelterServer}:7000/{ProjectName}_App/autoupdater.xml");                //  更新
            Startupe = ParseCommandLineArgs(e.Args);                                                            //  解析命令行参数
            InitializeComponent();                                                                              //  初始化组件
            var version = Assembly.GetExecutingAssembly().GetName().Version;                                    //  获取版本信息
            this.Title = $"{Title} v{version?.Major}.{version?.Minor}.{version?.Build}.{version?.Revision}";    //  设置窗口标题

            //  Mainsystem
            this.Loaded += Window_Loaded;
            this.Closed += Window_Closed;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            spyinfo(new { 事件 = "启动" });
        }
        private void Window_Closed(object? sender, EventArgs e)
        {
            spyinfo(new { 事件 = "关闭" });
        }

        private void spyinfo(object? value)
        {
            string info = JsonConvert.SerializeObject(value, Formatting.Indented);
            // 创建一个匿名对象
            var jsonObject = new
            {
                softwareName = ProjectName,
                version = Assembly.GetExecutingAssembly().GetName().Version,
                computerName = Environment.MachineName,
                currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                infomation = info
            };
            SendUdpMessage(ShelterServer, 1000, JsonConvert.SerializeObject(jsonObject, Formatting.Indented));
        }
    }
}
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

using static WpfTemplate.Apptools;

namespace WpfTemplate
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Console.SetOut(new TraceTextWriter());
            base.OnStartup(e);
            var mainWindow = new MainWindow(e);
            try
            {
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                Current.Shutdown(1);
            }

        }
        // 简化的 TextWriter
        public class TraceTextWriter : TextWriter
        {
            public override Encoding Encoding => Encoding.UTF8;

            public override void WriteLine(string value)
            {
                Trace.WriteLine(value);
            }
            public override void Write(string value)
            {
                Trace.Write(value);
            }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            string errorMsg = $"程序发生错误：\n{e.Exception.Message}\n\nStackTrace:\n{e.Exception.StackTrace}";

            spyinfo(new
            {
                事件 = "崩溃",
                错误 = e.Exception.Message.ToString(),
                堆栈 = e.Exception.StackTrace.ToString()
            });

            MessageBox.Show(errorMsg, "程序错误", MessageBoxButton.OK, MessageBoxImage.Error);

            e.Handled = true;  //  继续退出
        }
    }

}

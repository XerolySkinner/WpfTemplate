using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static Ramitta.lib.Basic;

namespace WpfTemplate
{
    public partial class MainWindow
    {
        private void TextBox_PreviewDragOver(object sender, DragEventArgs e)
        {
            // 检查拖放的数据是否包含文件
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void TextBox_PreviewDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // 获取文件路径数组
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files != null && files.Length > 0)
                {
                    // 显示第一个文件的完整路径
                    TextBox textBox = sender as TextBox;
                    textBox.Text = files[0];

                    if (textBox.Name == "输入文件地址")
                    {
                        //DebugBar(Debugtag, $"查询子表中", 警告橙色);
                        //刷新子表(files[0], 输入文件子表名);
                        //DebugBar(Debugtag, $"得到子表", 正常绿色);
                    }

                    // 或者只显示文件名
                    // txtFilePath.Text = System.IO.Path.GetFileName(files[0]);
                }
            }
            e.Handled = true;
        }
    }
}

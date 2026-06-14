using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using 基础设施层.Interface;
using 基础设施层.Service;
using 数据模型层.Entity;


namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class OperationLogViewModel:ObservableObject
    {
        //将数据表绑定到LogService的Logs集合中
        private readonly ILogService logService;
        public ObservableCollection<LogEntry> OperationLogs => logService.Logs;

        public OperationLogViewModel(ILogService log)
        {
            logService = log;
        }

        [RelayCommand]//导出文件方法实现
        public void Export()
        {
            var data = logService.Logs;
            if (data == null || data.Count == 0)
            {
                MessageBox.Show("没有数据可导出");
                return;
            }
            var dialog = new Microsoft.Win32.SaveFileDialog//弹出保存文件对话框，让用户选择保存位置和文件名
            {
                Filter = "CSV 文件 (*.csv)|*.csv",//只允许保存为 CSV 文件
                FileName = $"操作日志_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (dialog.ShowDialog() != true) return;//如果保存对话框被取消，则退出方法

            var lines = new List<string>();// 先定义一个字符串列表来存储学生数据

            // 1. 标题行（属性名）
            var header = "日志源，日志内容，时间,等级"; // 或使用反射动态生成
            lines.Add(header);//给这个字符串列表添加标题行

            // 2. 数据行
            foreach (var log in data)//遍历学生集合中的每个学生对象并且将其属性值格式化为 CSV 行添加到字符串列表中
            {
                // 处理字段中可能出现的逗号、引号
                var UserName = EscapeCsvField(log.Source);
                var Content = EscapeCsvField(log.Message);
                var DateTime = EscapeCsvField(log.Time.ToString());
                var Level = EscapeCsvField(log.Level);
                lines.Add($"{UserName},{Content},{DateTime},{Level}");
            }

            File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);// 将字符串列表写入到用户选择的文件路径中，使用 UTF-8 编码
            MessageBox.Show("导出成功！");
        }

        // 转义 CSV 字段
        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
                return $"\"{field.Replace("\"", "\"\"")}\"";//如果字段中包含逗号、引号或换行符，
                                                            //则用双引号包裹，并将内部的双引号替换为两个双引号

            return field;
        }
    }
}

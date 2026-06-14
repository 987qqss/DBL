using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using 数据模型层.Entity;


namespace 基础设施层.Interface
{
    public interface  ILogService
    {
        ObservableCollection<LogEntry> Logs { get; }

        void Trace(string message);

        void Debug(string message);

        void Info(string message);

        void Warn(string message);

        void Error(string message);

        void Error(Exception ex, string message = "");

        void Fatal(string message);
    }

}

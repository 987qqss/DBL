using NLog;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using 基础设施层.Interface;
using 数据模型层.Entity;

public class LogService : ILogService
{
    private readonly Logger _logger = LogManager.GetCurrentClassLogger();

    public ObservableCollection<LogEntry> Logs { get; } = new ObservableCollection<LogEntry>();

    public void Trace(string message)
    {
        WriteLog(LogLevel.Trace, message);
    }

    public void Debug(string message)
    {
        WriteLog(LogLevel.Debug, message);
    }

    public void Info(string message)
    {
        WriteLog(LogLevel.Info, message);
    }

    public void Warn(string message)
    {
        WriteLog(LogLevel.Warn, message);
    }

    public void Error(string message)
    {
        WriteLog(LogLevel.Error, message);
    }

    public void Error(Exception ex, string message = "")
    {
        _logger.Error(ex, message);

        AddToCollection(
            "Error",
            $"{message} {ex.Message}");
    }

    public void Fatal(string message)
    {
        WriteLog(LogLevel.Fatal, message);
    }

    private void WriteLog(LogLevel level,string message)
    {
        _logger.Log(level, message);

        AddToCollection(level.Name,message);
    }

    private readonly SynchronizationContext _syncContext = SynchronizationContext.Current;

    private void AddToCollection(string level,string message)
    {
        var log = new LogEntry
        {
            Time = DateTime.Now,
            Level = level,
            Message = message,
            Source = "System"
        };

        if (_syncContext != null)
        {
            _syncContext.Send(_ =>
            {
                Logs.Insert(0, log);
                if (Logs.Count > 1000)
                {
                    Logs.RemoveAt(Logs.Count - 1);
                }
            }, null);
        }
        else
        {
            lock (Logs)
            {
                Logs.Insert(0, log);
                if (Logs.Count > 1000)
                {
                    Logs.RemoveAt(Logs.Count - 1);
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace 数据模型层.Entity
{
    public class LogEntry
    {
        public DateTime Time { get; set; }

        public string Level { get; set; }

        public string Source { get; set; }

        public string Message { get; set; }
    }
}

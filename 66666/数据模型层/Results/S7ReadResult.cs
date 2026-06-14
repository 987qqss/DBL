using System;
using System.Collections.Generic;
using System.Text;

namespace 数据模型层.Results
{
    public class S7ReadResult
    {
        public bool Success { get; set; }
        public object? Value { get; set; }
        public string? Error { get; set; }
    }
}

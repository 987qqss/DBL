using System;
using System.Collections.Generic;
using System.Text;
using 数据模型层.Entity;

namespace 数据模型层.Results
{
    public class ModbusWriteCommand
    {
        public byte SlaveId { get; init; }
        public ushort StartAddress { get; init; }
        
        public object value {  get; init; }
        public ModbusFunctionCode Function { get; init; } // 功能码，用来区分类型

        public TaskCompletionSource<bool> Completion { get; init; } = new();// 用于异步等待写入结果
    }
}

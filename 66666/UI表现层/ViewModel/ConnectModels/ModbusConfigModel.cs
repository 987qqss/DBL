using S7.Net;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.ViewModel.ConnectModels
{
    public class ConnectionConfig
    {
        // ============ 通用配置 ============
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;
        public byte SlaveId { get; set; } = 1;

        // ============ RTU 配置 ============
        public string SelectedSerialPort { get; set; } = "COM1";
        public int SelectedBaudRate { get; set; } = 9600;
        public Parity SelectedParity { get; set; } = Parity.None;
        public int SelectedDataBits { get; set; } = 8;
        public StopBits SelectedStopBits { get; set; } = StopBits.One;

        // ============ S7 配置 ============
        public string S7IpAddress { get; set; } = "127.0.0.1";
        public CpuType SelectedS7CpuType { get; set; } = CpuType.S71500;
        public short S7Rack { get; set; } = 0;
        public short S7Slot { get; set; } = 1;
        public int S7LocalPort { get; set; } = 0;
    }
}

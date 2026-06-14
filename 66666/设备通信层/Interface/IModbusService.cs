
using System.IO.Ports;
using System.Text;

namespace 设备通信层.Interface
{
    public interface IModbusService
    {
        public int ReadTimeout { get; set; }//读取超时
        public int WriteTimeout { get; set; } //写入超时
        public int Retries { get; set; } //连接失败重连次数

        // ============ RTU 配置 ============
        public string ComPort { get; set; }
        public int BaudRate { get; set; } 
        public Parity Parity { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }

        // ============ TCP 配置 ============
        public string IpAddress { get; set; } 
        public int Port { get; set; } 
        public bool _isConnected {  get;}
        public void ConnectRtu();
        public void ConnectTcp(string IpAddress, int Port, byte SlaveId);
        public void Disconnect();

        public Task<ushort[]> ReadHoldingRegistersAsync(byte SlaveId, ushort startAddress, ushort count);

        public  Task<ushort[]> ReadInputRegistersAsync(byte SlaveId, ushort startAddress, ushort count);

        public  Task<bool[]> ReadCoilsAsync(byte SlaveId, ushort startAddress, ushort count);

        public  Task<bool[]> ReadInputsAsync(byte SlaveId, ushort startAddress, ushort count);

        public  Task WriteSingleRegisterAsync(byte SlaveId, ushort address, ushort value);//写单寄存器

        public Task WriteMultipleRegistersAsync(byte SlaveId, ushort startAddress, ushort[] values);//写多寄存器

        public  Task WriteSingleCoilAsync(byte SlaveId, ushort address, bool value);//写单线圈

        public  Task WriteMultipleCoilsAsync(byte SlaveId, ushort startAddress, bool[] values);//写多线圈
    }
}

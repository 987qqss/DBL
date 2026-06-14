using NModbus;
using NModbus.IO;
using System;
using System.IO.Ports;
using System.Net.Sockets;
using System.Threading.Tasks;
using NModbus.Serial;
using 设备通信层.Interface;


namespace 储能集装箱电池仓数据监测系统.Services
{
    /// <summary>
    /// Modbus 客户端封装，支持 RTU 和 TCP 两种模式。
    /// 面向 IModbusMaster 接口编程，自动管理连接生命周期。
    /// </summary>
    //Modbus封装类使用说明
    //RTU连接，需要获取当前串口名、波特率、数据位、停止位、校验位，然后创建ModbusService实例，将参数都赋值到这个对象里，
    //然后调用ConnectRtu方法，然后获取isConnect得到连接状态。
    public class ModbusService : IDisposable,IModbusService
    {
        private IModbusMaster _master;//定义接口字段，用于接收实例
        public bool _isConnected { get; set; }//是否连接

        // 保存底层物理连接对象，用于手动释放
        private SerialPort _serialPort;//串口类
        private TcpClient _tcpClient;//网口类

        // ============ 通用配置 ============
        //public byte SlaveId { get; set; } = 1;//从站地址
        public int ReadTimeout { get; set; } = 1000;//读取超时
        public int WriteTimeout { get; set; } = 1000;//写入超时
        public int Retries { get; set; } = 2;//连接失败重连次数

        // ============ RTU 配置 ============
        public string ComPort { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;

        // ============ TCP 配置 ============
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;

        /// <summary>
        /// 建立连接（RTU 模式）
        /// </summary>
        public void ConnectRtu()
        {
            Disconnect(); // 先清理旧连接

            // 使用局部变量，避免连接异常时污染类字段
            var serialPort = new SerialPort(ComPort, BaudRate, Parity, DataBits, StopBits)
            {
                Handshake = Handshake.None,
                ReadTimeout = ReadTimeout,
                WriteTimeout = WriteTimeout
            };

            try
            {
                serialPort.Open();
            }
            catch (Exception ex)
            {
                // 连接失败时确保释放串口资源
                serialPort.Dispose();//逻辑销毁对象
                throw new InvalidOperationException($"串口 {ComPort} 打开失败: {ex.Message}", ex);
            }

            // 串口成功打开后，再赋值和创建 Master
            _serialPort = serialPort;
            var factory = new ModbusFactory();
            _master = factory.CreateRtuMaster(_serialPort);//用该串口创建RTU主站
            ConfigureMaster();
            _isConnected = true;
        }

        /// <summary>
        /// 建立连接（TCP 模式）
        /// </summary>
        public void ConnectTcp(string IpAddress, int Port, byte SlaveId)
        {
            Disconnect(); // 先清理旧连接

            var tcpClient = new TcpClient
            {
                ReceiveTimeout = ReadTimeout,
                SendTimeout = WriteTimeout
            };

            try
            {
                // 同步连接，如果网络不通会在这里抛出异常
                tcpClient.Connect(IpAddress, Port);
            }
            catch (Exception ex)
            {
                tcpClient.Dispose();
                throw new InvalidOperationException($"TCP 连接 {IpAddress}:{Port} 失败: {ex.Message}", ex);
            }

            _tcpClient = tcpClient;
            var factory = new ModbusFactory();
            _master = factory.CreateMaster(_tcpClient);
            ConfigureMaster();
            _isConnected = true;
        }

        /// <summary>
        /// 统一配置 Master 参数
        /// </summary>
        private void ConfigureMaster()//配置主站参数
        {
            if (_master == null) return;

            _master.Transport.Retries = Retries;
            // 建议同时设置 NModbus 传输层的超时，保持与物理层一致
            _master.Transport.ReadTimeout = ReadTimeout;
            _master.Transport.WriteTimeout = WriteTimeout;
        }

        /// <summary>
        /// 断开连接并释放所有资源
        /// </summary>
        public void Disconnect()
        {
            _isConnected = false; // 先标记断开，防止其他线程继续调用

            // 1. 先释放 NModbus 的主站对象
            SafeDispose(ref _master);

            // 2. 关闭并释放物理连接
            if (_serialPort != null)
            {
                try { _serialPort.Close(); } catch { /* 静默处理 */ }
                SafeDispose(ref _serialPort);
            }

            if (_tcpClient != null)
            {
                try { _tcpClient.Close(); } catch { /* 静默处理 */ }
                // .NET Framework 的 TcpClient.Close() 就等于 Dispose
                // .NET Core/5+ 推荐直接 Dispose
                _tcpClient = null;
            }
        }

        /// <summary>
        /// 安全释放资源辅助方法
        /// </summary>
        private void SafeDispose<T>(ref T disposable) where T : IDisposable
        {
            try { disposable?.Dispose(); }
            catch { /* 静默处理 */ }
            finally { disposable = default; }
        }

        // ============ 核心异步读写方法 ============
        public async Task<ushort[]> ReadHoldingRegistersAsync(byte SlaveId, ushort startAddress, ushort count)
        {//读保持寄存器
            EnsureConnected();
            return await _master.ReadHoldingRegistersAsync(SlaveId, startAddress, count);
        }

        public async Task<ushort[]> ReadInputRegistersAsync(byte SlaveId, ushort startAddress, ushort count)
        {//读输入寄存器
            EnsureConnected();
            return await _master.ReadInputRegistersAsync(SlaveId, startAddress, count);
        }

        public async Task<bool[]> ReadCoilsAsync(byte SlaveId, ushort startAddress, ushort count)
        {//读线圈
            EnsureConnected();
            return await _master.ReadCoilsAsync(SlaveId, startAddress, count);
        }

        public async Task<bool[]> ReadInputsAsync(byte SlaveId, ushort startAddress, ushort count)
        {//读离散输入
            EnsureConnected();
            return await _master.ReadInputsAsync(SlaveId, startAddress, count);
        }

        public async Task WriteSingleRegisterAsync(byte SlaveId, ushort address, ushort value)//写单寄存器
        {
            EnsureConnected();
            await _master.WriteSingleRegisterAsync(SlaveId, address, value);
        }

        public async Task WriteMultipleRegistersAsync(byte SlaveId, ushort startAddress, ushort[] values)//写多寄存器
        {
            EnsureConnected();
            await _master.WriteMultipleRegistersAsync(SlaveId, startAddress, values);
        }

        public async Task WriteSingleCoilAsync(byte SlaveId, ushort address, bool value)//写单线圈
        {
            EnsureConnected();
            await _master.WriteSingleCoilAsync(SlaveId, address, value);
        }

        public async Task WriteMultipleCoilsAsync(byte SlaveId, ushort startAddress, bool[] values)//写多线圈
        {
            EnsureConnected();
            await _master.WriteMultipleCoilsAsync(SlaveId, startAddress, values);
        }

    

        private void EnsureConnected()
        {
            if (!_isConnected || _master == null)
                throw new InvalidOperationException("Modbus 连接未建立，请先调用 ConnectRtu 或 ConnectTcp。");
        }

        #region IDisposable 标准实现
        private bool _disposed = false;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    Disconnect();
                }
                // 释放非托管资源 (如果有)
                _disposed = true;
            }
        }

        ~ModbusService()
        {
            Dispose(false);
        }
        #endregion
    }
}
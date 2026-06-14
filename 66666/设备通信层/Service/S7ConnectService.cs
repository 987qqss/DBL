﻿﻿﻿using S7.Net;
using 数据模型层.Results;
using 设备通信层.Interface;

namespace 储能集装箱电池仓数据监测系统.Service
{
    /// <summary>
    /// S7 PLC服务类
    /// 封装S7协议通讯，支持连接、读取、写入和整块读取DB数据
    /// </summary>
    public class S7Service : IS7Service
    {
        /// <summary>
        /// PLC对象
        /// </summary>
        private Plc _plc;

        /// <summary>
        /// PLC IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// PLC机架号，一般为0
        /// </summary>
        public short Rack { get; set; }

        /// <summary>
        /// PLC槽号，S7-1200/1500一般为1
        /// </summary>
        public short Slot { get; set; }

        /// <summary>
        /// CPU类型
        /// </summary>
        public CpuType CpuType { get; set; }

        /// <summary>
        /// 是否已经连接PLC
        /// </summary>
        public bool IsConnected => _plc != null && _plc.IsConnected;

        /// <summary>
        /// 构造函数
        /// </summary>
        public S7Service()
        {
            // 默认配置
            CpuType = CpuType.S71500;
            IpAddress = "127.0.0.1";
            Rack = 0;
            Slot = 1;
        }

        /// <summary>
        /// 初始化PLC连接对象
        /// </summary>
        private void InitializePlc()
        {
            _plc = new Plc(CpuType, IpAddress, Rack, Slot);
        }

        /// <summary>
        /// 打开PLC连接
        /// </summary>
        public void Connect()
        {
            if (_plc == null)
            {
                InitializePlc();
            }

            if (!_plc.IsConnected)
            {
                _plc.Open();
            }
        }

        /// <summary>
        /// 关闭PLC连接
        /// </summary>
        public void Disconnect()
        {
            if (_plc != null && _plc.IsConnected)
            {
                _plc.Close();
            }
        }

        /// <summary>
        /// 异步读取单个变量
        /// </summary>
        /// <param name="address">PLC变量地址，例如 "DB100.DBD0"</param>
        /// <returns>读取到的值</returns>
        public async Task<S7ReadResult> TryRead(string address)
        {
            try
            {
                var value = await Task.Run(() => _plc.Read(address));

                return new S7ReadResult
                {
                    Value = value,
                    Success = true,
                    Error = null
                };
            }
            catch (Exception ex)
            {
                return new S7ReadResult
                {
                    Value = null,
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// 同步读取单个变量
        /// </summary>
        /// <param name="address">PLC变量地址，例如 "DB100.DBD0"</param>
        /// <returns>读取到的值</returns>
        public S7ReadResult Read(string address)
        {
            try
            {
                var value = _plc.Read(address);

                return new S7ReadResult
                {
                    Value = value,
                    Success = true,
                    Error = null
                };
            }
            catch (Exception ex)
            {
                return new S7ReadResult
                {
                    Value = null,
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        /// <summary>
        /// 异步写入单个变量
        /// </summary>
        /// <param name="address">PLC变量地址</param>
        /// <param name="value">要写入的值</param>
        public async Task WriteAsync(string address, object value)
        {
            await Task.Run(() =>
            {
                try
                {
                    _plc.Write(address, value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"PLC写入异常: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 整块读取DB数据（返回byte数组）
        /// 适合一次性读取多个连续变量
        /// </summary>
        /// <param name="db">DB号，例如 100</param>
        /// <param name="startByteAdr">起始字节地址，例如0</param>
        /// <param name="count">要读取的字节数</param>
        /// <returns>byte数组</returns>
        public byte[] ReadBytes(int db, int startByteAdr, int count)
        {
            try
            {
                return _plc.ReadBytes(S7.Net.DataType.DataBlock, db, startByteAdr, count);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PLC整块读取异常: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 将读取的byte数组转换成float（REAL类型）
        /// S7.Net默认使用Big-Endian
        /// </summary>
        public float BytesToFloat(byte[] data, int startIndex = 0)
        {
            if (data == null || data.Length < startIndex + 4)
                return 0f;

            byte[] floatBytes = new byte[4];
            Array.Copy(data, startIndex, floatBytes, 0, 4);
            Array.Reverse(floatBytes);
            return BitConverter.ToSingle(floatBytes, 0);
        }

        /// <summary>
        /// 将读取的byte数组转换成short（INT类型）
        /// </summary>
        public short BytesToInt16(byte[] data, int startIndex = 0)
        {
            if (data == null || data.Length < startIndex + 2)
                return 0;

            byte[] intBytes = new byte[2];
            Array.Copy(data, startIndex, intBytes, 0, 2);
            Array.Reverse(intBytes);
            return BitConverter.ToInt16(intBytes, 0);
        }

        /// <summary>
        /// 将读取的byte数组转换成bool（位地址）
        /// </summary>
        public bool BytesToBool(byte[] data, int byteIndex, int bitIndex)
        {
            if (data == null || data.Length <= byteIndex || bitIndex < 0 || bitIndex > 7)
                return false;

            return (data[byteIndex] & (1 << bitIndex)) != 0;
        }

        /// <summary>
        /// 释放PLC资源
        /// </summary>
        public void Dispose()
        {
            try
            {
                Disconnect();
                _plc?.Close();
                _plc = null;
            }
            catch { }
        }

        Task<S7ReadResult> IS7Service.TryRead(string address)
        {
            throw new NotImplementedException();
        }

        S7ReadResult IS7Service.Read(string address)
        {
            throw new NotImplementedException();
        }
    }
}
using S7.Net;
using 数据模型层.Results;


namespace 设备通信层.Interface
{
    /// <summary>
    /// S7 PLC服务接口
    /// 定义S7协议通信的标准契约，支持连接、读取、写入操作
    /// </summary>
    public interface IS7Service : IDisposable
    {
        /// <summary>
        /// 是否已经连接到PLC
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// PLC IP地址
        /// </summary>
        string IpAddress { get; set; }

        /// <summary>
        /// PLC机架号
        /// </summary>
        short Rack { get; set; }

        /// <summary>
        /// PLC槽号
        /// </summary>
        short Slot { get; set; }

        /// <summary>
        /// CPU类型
        /// </summary>
        CpuType CpuType { get; set; }

        /// <summary>
        /// 打开PLC连接
        /// </summary>
        void Connect();

        /// <summary>
        /// 关闭PLC连接
        /// </summary>
        void Disconnect();

        /// <summary>
        /// 异步读取单个变量
        /// </summary>
        /// <param name="address">PLC变量地址，例如 "DB100.DBD0"</param>
        /// <returns>读取结果</returns>
        Task<S7ReadResult> TryRead(string address);

        /// <summary>
        /// 同步读取单个变量
        /// </summary>
        /// <param name="address">PLC变量地址</param>
        /// <returns>读取结果</returns>
        S7ReadResult Read(string address);

        /// <summary>
        /// 异步写入单个变量
        /// </summary>
        /// <param name="address">PLC变量地址</param>
        /// <param name="value">要写入的值</param>
        Task WriteAsync(string address, object value);

        /// <summary>
        /// 整块读取DB数据（返回byte数组）
        /// </summary>
        /// <param name="db">DB号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="count">要读取的字节数</param>
        /// <returns>byte数组</returns>
        byte[] ReadBytes(int db, int startByteAdr, int count);
    }
}
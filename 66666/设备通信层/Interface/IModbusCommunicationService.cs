
using 数据模型层.Entity;
using 数据模型层.Results;

namespace 设备通信层.Interface
{
    public interface IModbusCommunicationService
    {
        public void Start(CancellationToken appShutdownToken);
        public void Stop();

        public  Task ReadProducer(CancellationToken ct);
        public Task ReadConsumer(CancellationToken ct);
        public Task WriteProducer(ModbusWriteCommand command, CancellationToken ct);
        public  Task WriteConsumer(CancellationToken ct);

        public Dictionary<(byte SlaveId, ushort Address, ModbusFunctionCode Function), object> GetPointMap();
    }
}

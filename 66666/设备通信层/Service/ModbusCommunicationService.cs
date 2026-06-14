
using System.IO.Pipelines;
using System.Threading.Channels;
using System.Windows;
using 数据模型层.Entity;
using 数据模型层.Results;
using 数据模型层.Static;
using 设备通信层.Interface;

namespace 储能集装箱电池仓数据监测系统.Service
{
    //这个类用于封装通信层服务，读取和写入Modbus数据，提供给ViewModel调用
    public class ModbusCommunicationService: IModbusCommunicationService
    {
        private readonly IModbusService Master;
        private readonly Channel<ModbusReadResult> _readChannel;//读取数据的消息队列
        private CancellationTokenSource _readCts;//读数据控制器

        private readonly Channel<ModbusWriteCommand> _writeChannel;//写入数据的消息队列
        private CancellationTokenSource _writeCts;//写数据控制器

        public ModbusCommunicationService(IModbusService modbusService)
        {
            Master = modbusService;
            //设置消息队列的容量，避免过多数据积压导致内存问题
            _readChannel = Channel.CreateBounded<ModbusReadResult>(100);
            _writeChannel = Channel.CreateBounded<ModbusWriteCommand>(50);
        }

        public void Start(CancellationToken appShutdownToken)//启动消费者
        {
            _readCts = CancellationTokenSource.CreateLinkedTokenSource(appShutdownToken);
            _writeCts = CancellationTokenSource.CreateLinkedTokenSource(appShutdownToken);

            Task.Run(() => ReadConsumer(_readCts.Token));
            Task.Run(() => WriteConsumer(_writeCts.Token));
        }

        public void Stop()//停止消费者，取消所有操作
        {
            _readCts.Cancel();
            _writeCts.Cancel();
        }

        public async Task ReadProducer(CancellationToken ct)//读数据生产者，负责从设备读取数据写入到消息队列
        {
            
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    //读取温度和湿度
                    var temp = await Master.ReadInputRegistersAsync(PointTable.Temp1.SlaveId, PointTable.Temp1.Address, 2);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Temp1.SlaveId,
                        StartAddress = PointTable.Temp1.Address,
                        Function = ModbusFunctionCode.InputRegister,
                        RegisterValues = temp,
                    }, ct);

                    //读取三个除湿机状态
                    var dehumidifierStatus = await Master.ReadCoilsAsync(PointTable.Dehumidifier1.SlaveId, PointTable.Dehumidifier1.Address, 3);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Dehumidifier1.SlaveId,
                        StartAddress = PointTable.Dehumidifier1.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = dehumidifierStatus,
                    }, ct);

                    //读取工业空调
                    var acStatus = await Master.ReadCoilsAsync(PointTable.AirConditioner.SlaveId, PointTable.AirConditioner.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.AirConditioner.SlaveId,
                        StartAddress = PointTable.AirConditioner.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = acStatus,
                    }, ct);

                    //读取液冷机组温度  输入寄存器
                    var liquidCoolingStatus = await Master.ReadInputRegistersAsync(PointTable.LiquidTemperature.SlaveId, PointTable.LiquidTemperature.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.LiquidTemperature.SlaveId,
                        StartAddress = PointTable.LiquidTemperature.Address,
                        Function = ModbusFunctionCode.InputRegister,
                        RegisterValues = liquidCoolingStatus,
                    }, ct);

                    //读取液冷机组制冷点和制热点 保持寄存器
                    var liquidCoolingSetpoint = await Master.ReadHoldingRegistersAsync(PointTable.LiquidSetCoolTemp.SlaveId, PointTable.LiquidSetCoolTemp.Address, 2);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.LiquidSetCoolTemp.SlaveId,
                        StartAddress = PointTable.LiquidSetCoolTemp.Address,
                        Function = ModbusFunctionCode.HoldingRegister,
                        RegisterValues = liquidCoolingSetpoint,
                    }, ct);

                    //读取水浸传感器状态 线圈
                    var waterSensorStatus = await Master.ReadCoilsAsync(PointTable.WaterSensor1.SlaveId, PointTable.WaterSensor1.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.WaterSensor1.SlaveId,
                        StartAddress = PointTable.WaterSensor1.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = waterSensorStatus,
                    }, ct);
                    var waterSensorStatus2 = await Master.ReadCoilsAsync(PointTable.WaterSensor2.SlaveId, PointTable.WaterSensor2.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.WaterSensor2.SlaveId,
                        StartAddress = PointTable.WaterSensor2.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = waterSensorStatus2,
                    }, ct);

                    //读取熔断器状态 线圈
                    var fuseStatus = await Master.ReadCoilsAsync(PointTable.Fuse1.SlaveId, PointTable.Fuse1.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Fuse1.SlaveId,
                        StartAddress = PointTable.Fuse1.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = fuseStatus,
                    }, ct);
                    var fuseStatus2 = await Master.ReadCoilsAsync(PointTable.Fuse2.SlaveId, PointTable.Fuse2.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Fuse2.SlaveId,
                        StartAddress = PointTable.Fuse2.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = fuseStatus2,
                    }, ct);
                    var fuseStatus3 = await Master.ReadCoilsAsync(PointTable.Fuse3.SlaveId, PointTable.Fuse3.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Fuse3.SlaveId,
                        StartAddress = PointTable.Fuse3.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = fuseStatus3,
                    }, ct);

                    //读取烟雾传感器状态 线圈
                    var smokeSensorStatus = await Master.ReadCoilsAsync(PointTable.SmokeAlarm.SlaveId, PointTable.SmokeAlarm.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.SmokeAlarm.SlaveId,
                        StartAddress = PointTable.SmokeAlarm.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = smokeSensorStatus,
                    }, ct);

                    //读取火警传感器状态 线圈
                    var fireSensorStatus = await Master.ReadCoilsAsync(PointTable.FireSystemState.SlaveId, PointTable.FireSystemState.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.FireSystemState.SlaveId,
                        StartAddress = PointTable.FireSystemState.Address,
                        Function = ModbusFunctionCode.Coil,
                        CoilValues = fireSensorStatus,
                    }, ct);

                    //轮询间隔，避免过于频繁读取导致设备压力过大
                    await Task.Delay(1000, ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    //处理读取异常，例如记录日志或通知用户
                    Console.WriteLine($"读取数据时发生错误: {ex.Message}");
                }
                // 处理读取到的数据
            }
        }

        

        public async Task ReadConsumer(CancellationToken ct)//读数据消费者，负责从消息队列读取数据写入点表
        {
            
            await foreach (var result in _readChannel.Reader.ReadAllAsync(ct))//异步循环从消息队列中读取数据
            {
                
                PointTable.Update(this,result);//执行点表中的数据更新事件，这个数据更新事件可以让ViewModel添加，
                                                   //这样就可以把数据更新的代码转移到ViewModel中去，
                                                   //既可以让这部分代码在ViewModel中好切换到UI线程
                                                   //又可以解耦，添加扩展性
                //UpdatePointValue(result, pointMap);//将读取到的数据根据字典查找到对应的设备点并且更新
            }
        }

        public async Task WriteProducer(ModbusWriteCommand command, CancellationToken ct)//写数据生产者，负责将点表数据放入消息队列
        {
            await _writeChannel.Writer.WriteAsync(command, ct);
            var timeoutTask = Task.Delay(5000, ct);
            var completedTask = await Task.WhenAny(command.Completion.Task, timeoutTask);
            if (completedTask == timeoutTask)
                throw new TimeoutException("写入超时");
            await command.Completion.Task; // 传播成功或失败
        }
        public async Task WriteConsumer(CancellationToken ct)//写数据消费者，负责从消息队列中读取写入命令并写入到设备中
        {
            await foreach (var command in _writeChannel.Reader.ReadAllAsync(ct))
            {
                try
                {
                    switch (command.Function)
                    {
                        case ModbusFunctionCode.Coil:
                            await Master.WriteSingleCoilAsync(command.SlaveId, command.StartAddress, (bool)command.value);
                            break;

                        case ModbusFunctionCode.HoldingRegister:
                            await Master.WriteSingleRegisterAsync(command.SlaveId, command.StartAddress, (ushort)command.value);
                            break;

                        default:
                            // 不支持写入的功能码，必须通知生产者失败
                            throw new InvalidOperationException($"不支持写入功能码: {command.Function}");
                    }

                    command.Completion.SetResult(true); // 成功
                }
                catch (Exception ex)
                {
                    command.Completion.SetException(ex); // 失败，含不支持功能码的异常
                }
            }
        }

        //根据点表构建一个字典，方便根据SlaveId和Address找到对应的点表对象
        public Dictionary<(byte SlaveId, ushort Address, ModbusFunctionCode Function), object> GetPointMap()
        {
            var map = new Dictionary<(byte SlaveId, ushort Address, ModbusFunctionCode Function), object>();

            map[(PointTable.Temp1.SlaveId, PointTable.Temp1.Address, ModbusFunctionCode.InputRegister)] = PointTable.Temp1;
            map[(PointTable.Humidity1.SlaveId, PointTable.Humidity1.Address, ModbusFunctionCode.InputRegister)] = PointTable.Humidity1;

            map[(PointTable.Dehumidifier1.SlaveId, PointTable.Dehumidifier1.Address, ModbusFunctionCode.Coil)] = PointTable.Dehumidifier1;
            map[(PointTable.Dehumidifier2.SlaveId, PointTable.Dehumidifier2.Address, ModbusFunctionCode.Coil)] = PointTable.Dehumidifier2;
            map[(PointTable.Dehumidifier3.SlaveId, PointTable.Dehumidifier3.Address, ModbusFunctionCode.Coil)] = PointTable.Dehumidifier3;

            map[(PointTable.AirConditioner.SlaveId, PointTable.AirConditioner.Address, ModbusFunctionCode.Coil)] = PointTable.AirConditioner;

            map[(PointTable.LiquidTemperature.SlaveId, PointTable.LiquidTemperature.Address, ModbusFunctionCode.InputRegister)] = PointTable.LiquidTemperature;
            map[(PointTable.LiquidSetCoolTemp.SlaveId, PointTable.LiquidSetCoolTemp.Address, ModbusFunctionCode.HoldingRegister)] = PointTable.LiquidSetCoolTemp;
            map[(PointTable.LiquidSetHeatTemp.SlaveId, PointTable.LiquidSetHeatTemp.Address, ModbusFunctionCode.HoldingRegister)] = PointTable.LiquidSetHeatTemp;
            map[(PointTable.WaterSensor1.SlaveId, PointTable.WaterSensor1.Address, ModbusFunctionCode.Coil)] = PointTable.WaterSensor1;
            map[(PointTable.WaterSensor2.SlaveId, PointTable.WaterSensor2.Address, ModbusFunctionCode.Coil)] = PointTable.WaterSensor2;

            map[(PointTable.Fuse1.SlaveId, PointTable.Fuse1.Address, ModbusFunctionCode.Coil)] = PointTable.Fuse1;
            map[(PointTable.Fuse2.SlaveId, PointTable.Fuse2.Address, ModbusFunctionCode.Coil)] = PointTable.Fuse2;
            map[(PointTable.Fuse3.SlaveId, PointTable.Fuse3.Address, ModbusFunctionCode.Coil)] = PointTable.Fuse3;

            map[(PointTable.SmokeAlarm.SlaveId, PointTable.SmokeAlarm.Address, ModbusFunctionCode.Coil)] = PointTable.SmokeAlarm;
            map[(PointTable.FireSystemState.SlaveId, PointTable.FireSystemState.Address, ModbusFunctionCode.Coil)] = PointTable.FireSystemState;

            return map;
        }
    }
}

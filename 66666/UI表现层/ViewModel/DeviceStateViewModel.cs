using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Channels;
using System.Windows;
using 数据模型层.Entity;
using 数据模型层.Results;
using 数据模型层.Static;
using 设备通信层.Interface;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class DeviceStateViewModel:ObservableObject
    {
        private readonly IModbusService _modbusService;
        private readonly IModbusCommunicationService _Communication;

        [ObservableProperty]
        public static bool isPolling;//轮询状态
        private CancellationTokenSource _cts;

        [ObservableProperty]
        private static string userName;

        //温湿度传感器
        public DevicePoint<float> Temperature => PointTable.Temp1;
     
        public DevicePoint<float> Humidity => PointTable.Humidity1;
        //水浸

        public DevicePoint<bool> WISState => PointTable.WaterSensor1;
        //液冷机组
        public  DevicePoint<float> BatTemp => PointTable.LiquidTemperature;
        public  DevicePoint<float> CoolSet => PointTable.LiquidSetCoolTemp; 
        public  DevicePoint<float> HeatSet => PointTable.LiquidSetHeatTemp;
        //熔断器

        public  DevicePoint<bool> Fuse1_State => PointTable.Fuse1;
        public  DevicePoint<bool> Fuse2_State => PointTable.Fuse2;
        public  DevicePoint<bool> Fuse3_State => PointTable.Fuse3;

        //工业空调
        public DevicePoint<bool> AirCondition => PointTable.AirConditioner;
   

        //消防系统
        public DevicePoint<bool> FireAlram => PointTable.FireSystemState;
        public DevicePoint<bool> SmokeAlarm => PointTable.SmokeAlarm;

        //除湿机
        public DevicePoint<bool> Dehumidifier1_State=> PointTable.Dehumidifier1;
        public DevicePoint<bool> Dehumidifier2_State=> PointTable.Dehumidifier2;
        public DevicePoint<bool> Dehumidifier3_State=> PointTable.Dehumidifier3;

        //待添加的设备


        private void UpdatePointValue(ModbusReadResult result, Dictionary<(byte, ushort, ModbusFunctionCode), object> pointMap)
        {
            if (result.Function == ModbusFunctionCode.Coil || result.Function == ModbusFunctionCode.DiscreteInput)
            {
                for (var i = 0; i < result.CoilValues.Length; i++)
                {
                    ushort address = (ushort)(result.StartAddress + i);
                    if (pointMap.TryGetValue((result.SlaveId, address, result.Function), out var point))
                    {
                        if (point is DevicePoint<bool> boolPoint)
                            boolPoint.Value = result.CoilValues[i];
                    }
                }
            }
            else
            {
                for (var i = 0; i < result.RegisterValues.Length; i++)
                {
                    ushort address = (ushort)(result.StartAddress + i);
                    if (pointMap.TryGetValue((result.SlaveId, address, result.Function), out var point))
                    {
                        if (point is DevicePoint<float> floatPoint)
                            floatPoint.Value = result.RegisterValues[i];
                    }
                }
            }
        }

        public DeviceStateViewModel(IModbusService modbus,IModbusCommunicationService community)
        {
            _modbusService = modbus;
            _Communication = community;
           if(UserSession.IsLogin)//如果登录成功了，给界面上的用户名绑定当前登录用户
                UserName = UserSession.CurrentUser.UserName;
            // 初始化后立刻启动消费者（它一辈子只启动一次）
            _cts = new CancellationTokenSource();
            PointTable.DataUpdated += OnDataReceived;//放到点表里定义的事件里面去
            Task.Run(()=> _Communication.ReadConsumer(_cts.Token));
        
        }
        private void OnDataReceived(object sender, ModbusReadResult result)//把切换UI线程和更新数据的代码放到事件里面去
        {
            Application.Current.Dispatcher.InvokeAsync(async () =>//在UI线程中处理数据更新
            {
                var pointMap = _Communication.GetPointMap();//构建点表映射字典
                UpdatePointValue(result, pointMap);
                //消费者者一直在后台运行，等待生产者写入数据并更新UI
            });
        }



        [RelayCommand]
        public async Task ReadPoll()
        {
            if (!_modbusService._isConnected)
            {
                MessageBox.Show("请连接设备");
                return;
            }
            if (IsPolling) return;
            _cts = new CancellationTokenSource();
            IsPolling = true;
            try { await _Communication.ReadProducer(_cts.Token); }//生产者启动，开始轮询读取数据并写入队列，直到外部调用 StopPolling() 取消
            finally { IsPolling = false; }//异步启动轮询
        }


        [RelayCommand]
        public void StopPoll()
        {
            _cts?.Cancel();
            IsPolling = false;//关闭轮询
        }


    }




}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Windows;
using 基础设施层.Interface;
using 基础设施层.Service;
using 数据模型层.Entity;
using 数据模型层.Static;
using 设备通信层.Interface;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class OperateViewModel:ObservableObject
    {
        private readonly IModbusService _modbusService;
        private readonly ILogService _logger;
        public DevicePoint<float> CoolSet => PointTable.LiquidSetCoolTemp;//绑定液冷机组的制冷点输入框
        public DevicePoint<float> HeatSet => PointTable.LiquidSetHeatTemp;//绑定液冷机组的制热点输入框

        public OperateViewModel(IModbusService modbus) 
        {
            _modbusService = modbus;
            if (_modbusService._isConnected)
            {
                MessageBox.Show("请先连接设备");
                return;
            }
            try
            {
                //实例化窗口时就加载数据
                LoadData();
            }
            

            catch (Exception ex)
            {
                MessageBox.Show($"写入失败:{ex.Message}");
            }
        }

        public async Task LoadData()
        {
            ushort[] CoolSet = await _modbusService.ReadHoldingRegistersAsync(PointTable.LiquidSetCoolTemp.SlaveId, PointTable.LiquidSetCoolTemp.Address, 1);
            PointTable.LiquidSetCoolTemp.Value = CoolSet[0] / 10f;//保留一位小数，写入数据是*10，读取数据时/10

            ushort[] HeatSet = await _modbusService.ReadHoldingRegistersAsync(PointTable.LiquidSetHeatTemp.SlaveId, PointTable.LiquidSetHeatTemp.Address, 1);
            PointTable.LiquidSetHeatTemp.Value = HeatSet[0] / 10f;
        }

        [RelayCommand]//空调开关按钮
        public async Task AirConditioner()
        {
            await WriteData<bool>(PointTable.AirConditioner);
            //LogService.AddLog($"操作空调：{PointTable.AirConditioner.Value}");//每个操作按钮按下添加操作日志
        }

        public async Task WriteData<T>(DevicePoint<T> point) //不同按钮的写入的都是设备点，设备点之间只有值类型不同，直接写个泛型函数
        {
            if (_modbusService._isConnected)
            {
                MessageBox.Show("请先连接设备");
                return;
            }

            try
            {
                if(point.ModbusType == ModbusFunctionCode.Coil)//如果是线圈类型就调用写入单线圈方法
                {
                    if(point.Value is bool value)//如果point.Value是布尔类型就赋值给value
                    {
                        bool targetState = !value;//将当前设备状态取反
                        await _modbusService.WriteSingleCoilAsync(point.SlaveId, point.Address, targetState);//写入设备
                        point.Value = (T)(object)targetState;//将修改后的状态写入点表
                        //要将bool类型转换成泛型需要先转换成object类型
                       // LogService.AddLog($"操作{point.Name}：{point.Value}");//将操作跟新到日志

                    }
                    
                }
                if(point.ModbusType == ModbusFunctionCode.HoldingRegister)//如果是保持寄存器类型就调用写入单个寄存器方法
                {
                    if (point.Value is float value)//数据点定义的是float类型，先取出float类型的的Value
                    {
                        ushort uValue = (ushort)(value*10);//将float类型乘以10再转换成ushort类型，因为直接转换会丢失小数，
                                                           //AI说工业一般都是这么转换的，然后读取数据的时候在乘以10
                        await _modbusService.WriteSingleRegisterAsync(point.SlaveId, point.Address, uValue);
                        //LogService.AddLog($"操作{point.Name}：{point.Value}");//将操作跟新到日志
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"写入失败:{ex.Message}");
            }
        }

        [RelayCommand]//一号除湿机开关
        public async Task Dehumidifier1()
        {
            await WriteData<bool>(PointTable.Dehumidifier1);
           
        }

        [RelayCommand]//二号除湿机开关
        public async Task Dehumidifier2()
        {
            await WriteData<bool>(PointTable.Dehumidifier2);

        }

        [RelayCommand]//三号除湿机开关
        public async Task Dehumidifier3()
        {
            await WriteData<bool>(PointTable.Dehumidifier3);//修改哪里的数据只需要传入数据点就行
        }

        [RelayCommand]
        public async Task CoolWrite() //写入制冷点
        {
            await WriteData<float>(PointTable.LiquidSetCoolTemp);
        }

        [RelayCommand]
        public async Task HeatWrite()//写入制热点
        {
     
            await WriteData<float>(PointTable.LiquidSetHeatTemp);
        }
    }
}

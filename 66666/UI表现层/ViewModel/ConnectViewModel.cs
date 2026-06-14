using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;
using 储能集装箱电池仓数据监测系统.Message;
using 基础设施层.Service;
using 基础设施层.Interface;
using 设备通信层.Interface;
using 储能集装箱电池仓数据监测系统.ViewModel.ConnectModels;
using S7.Net;
using 数据模型层.Entity;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class ConnectViewModel : ObservableObject
    {
        #region 服务依赖

        private readonly IModbusService _modbusService;
        private readonly IS7Service _s7Service;
        private readonly IJsonSerializer _serializer;
        private readonly ILogService _log;
        #endregion

        //配置的地址
        private string address = "E:\\凯宜利特\\储能系统\\66666\\储能集装箱电池仓数据监测系统\\ConnectConfig";

        #region TCP连接配置

        [ObservableProperty]
        private string _ipAddress = "127.0.0.1";

        [ObservableProperty]
        private int _port = 502;

        [ObservableProperty]
        private byte _slaveId = 1;

        #endregion

        #region RTU连接配置

        public ObservableCollection<string> SerialPorts { get; } = new ObservableCollection<string>();

        [ObservableProperty]
        private string? _selectedSerialPort;

        public ObservableCollection<int> BaudRate { get; } = new() { 2400, 4800, 9600, 19200, 38400, 57600, 115200 };

        public ObservableCollection<int> DataBits { get; } = new() { 5, 6, 7, 8 };

        public ObservableCollection<StopBits> StopBit { get; } = new()
        { StopBits.One, StopBits.OnePointFive, StopBits.Two };

        public ObservableCollection<Parity> Pari { get; } = new() { Parity.None, Parity.Odd, Parity.Even };

        [ObservableProperty]
        private int _selectedBaudRate = 9600;

        [ObservableProperty]
        private int _selectedDataBits = 8;

        [ObservableProperty]
        private StopBits _selectedStopBits = System.IO.Ports.StopBits.One;

        [ObservableProperty]
        private Parity _selectedParity;

        #endregion

        #region S7连接配置

        [ObservableProperty]
        private string _s7IpAddress = "127.0.0.1";

        public ObservableCollection<CpuType> S7CpuTypes { get; } = new ObservableCollection<CpuType>
        {
            CpuType.S71200,
            CpuType.S71500,
            CpuType.S7300,
            CpuType.S7400,
            CpuType.S7200,
            CpuType.S7200Smart
        };

        [ObservableProperty]
        private CpuType _selectedS7CpuType = CpuType.S71500;

        [ObservableProperty]
        private short _s7Rack = 0;

        [ObservableProperty]
        private short _s7Slot = 1;

        [ObservableProperty]
        private int _s7LocalPort = 0;

        #endregion

        #region 连接状态

        [ObservableProperty]
        private int _selectedConnectionTypeIndex;

        [ObservableProperty]
        private bool _isConnect = false;

        #endregion

        #region 构造函数

        public ConnectViewModel(IModbusService modbusService, IS7Service s7Service,IJsonSerializer json,ILogService log)
        {
            _modbusService = modbusService;
            _s7Service = s7Service;
            _serializer = json;
            _log = log;
            IsConnect = _modbusService._isConnected || _s7Service.IsConnected;
            LoadSerialPorts();
        }

        private void LoadSerialPorts()
        {
            SerialPorts.Clear();
            foreach (string portName in SerialPort.GetPortNames())
            {
                SerialPorts.Add(portName);
            }
        }

        #endregion

        #region RTU连接命令

        [RelayCommand]
        public void Connect()
        {
            try
            {
                _modbusService.ComPort = SelectedSerialPort;
                _modbusService.BaudRate = SelectedBaudRate;
                _modbusService.DataBits = SelectedDataBits;
                _modbusService.StopBits = SelectedStopBits;
                _modbusService.Parity = SelectedParity;

                _modbusService.ConnectRtu();
                IsConnect = _modbusService._isConnected;

                if (IsConnect)
                {
                    string str = "RTU连接成功！";
                    MessageBox.Show(str);
                    _log.Info(str);
                    _log.Logs.Add(new LogEntry()
                    {
                          Time = DateTime.Now,
                          Message = str,
                          Level = "Inof",
                          Source = "连接窗口"

                    });
                }
            }
            catch (Exception ex)
            {
                string str = "RTU连接失败！";
                MessageBox.Show(str);
                _log.Error(str);
                _log.Logs.Add(new LogEntry()
                {
                    Time = DateTime.Now,
                    Message = str,
                    Level = "Error",
                    Source = "连接窗口"

                });
                MessageBox.Show($"{str}：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region TCP连接命令

        [RelayCommand]
        public void Cancel()
        {
            try
            {
                _modbusService.ConnectTcp(IpAddress, Port, SlaveId);
                IsConnect = _modbusService._isConnected;

                if (IsConnect)
                {
                    MessageBox.Show("TCP连接成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"TCP连接失败：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region S7连接命令

        [RelayCommand]
        public void S7Connect()
        {
            try
            {
                _s7Service.IpAddress = S7IpAddress;
                _s7Service.CpuType = SelectedS7CpuType;
                _s7Service.Rack = S7Rack;
                _s7Service.Slot = S7Slot;

                _s7Service.Connect();
                IsConnect = _s7Service.IsConnected;

                if (IsConnect)
                {
                    MessageBox.Show("S7连接成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"S7连接失败：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region 断开连接命令

        [RelayCommand]
        public void Break()
        {
            try
            {
                _modbusService.Disconnect();
                _s7Service.Disconnect();

                IsConnect = false;
                MessageBox.Show("连接已断开！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开连接失败：{ex.Message}");
            }
        }

        #endregion

        [RelayCommand]
        public void SaveConfig()
        {
            try
            {
                //创建配置对象，保存UI的配置到对象中
                var config = new ConnectionConfig
                {
                    IpAddress = IpAddress,
                    Port = Port,
                    SlaveId = SlaveId,
                    SelectedSerialPort = SelectedSerialPort,
                    SelectedBaudRate = SelectedBaudRate,
                    SelectedDataBits = SelectedDataBits,
                    SelectedStopBits = SelectedStopBits,
                    SelectedParity = SelectedParity,
                    S7IpAddress = S7IpAddress,
                    SelectedS7CpuType = SelectedS7CpuType,
                    S7Rack = S7Rack,
                    S7Slot = S7Slot,
                    S7LocalPort = S7LocalPort
                };
                
                var dialog = new SaveFileDialog//打开地址配置弹窗
                {
                    Filter = "配方文件|*.recipe|参数配置文件|*.json|日志文件|*.csv;*.log|所有文件|*.*",
                    DefaultExt = ".json",
                    FileName = "ConnectConfig",
                    InitialDirectory = address
                };
                _serializer.SaveToFile(config,address);//将配置保存到文件中
                MessageBox.Show("保存成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存连接配置失败：{ex.Message}");
            }
        }
        [RelayCommand]
        public void LoadConfig()
        {
            try
            {
                var config = new ConnectionConfig();
                config =_serializer.LoadFromFile<ConnectionConfig>(address);//根据返回类型和地址来获取json文件然后反序列化到config对象中
                IpAddress = config.IpAddress;
                    Port = config.Port;
                    SlaveId = config.SlaveId;
                    SelectedSerialPort = config.SelectedSerialPort;
                    SelectedBaudRate = config.SelectedBaudRate;
                    SelectedDataBits = config.SelectedDataBits;
                    SelectedStopBits = config.SelectedStopBits;
                    SelectedParity = config.SelectedParity;
                    S7IpAddress = config.S7IpAddress;
                    SelectedS7CpuType = config.SelectedS7CpuType;
                    S7Rack = config.S7Rack;
                    S7Slot = config.S7Slot;
                    S7LocalPort = config.S7LocalPort;
                //将反序列化的数据更新到UI中
            }
            catch { }
        }
    }
}
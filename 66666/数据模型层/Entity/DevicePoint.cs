
using CommunityToolkit.Mvvm.ComponentModel;

namespace 数据模型层.Entity
{
    // 设备点位类，支持属性变更通知，用于WPF绑定
    public partial class DevicePoint<T> : ObservableObject
    {
        // 点位名称
        public string Name { get; set; }

        // 从站地址
        public byte SlaveId { get; set; }

        // Modbus地址（偏移地址）
        public ushort Address { get; set; }

        // 功能码类型
        public ModbusFunctionCode ModbusType { get; set; }

        // 设备值，支持属性变更通知
        [ObservableProperty]
        private T _value;

        // 报警状态，支持属性变更通知
        [ObservableProperty]
        private bool _isAlarm;

        // 单位
        public string Unit { get; set; }

        // 描述
        public string Description { get; set; }
    }
}
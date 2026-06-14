using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using 储能集装箱电池仓数据监测系统.Message;
using 储能集装箱电池仓数据监测系统.ViewModel;

namespace 储能集装箱电池仓数据监测系统.View
{
    /// <summary>
    /// DeviceStateView.xaml 的交互逻辑
    /// </summary>
    public partial class DeviceStateView : UserControl
    {
        public DeviceStateView(DeviceStateViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            
        }
    }
}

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
using 储能集装箱电池仓数据监测系统.Services;
using 储能集装箱电池仓数据监测系统.ViewModel;

namespace 储能集装箱电池仓数据监测系统.View
{
    /// <summary>
    /// ConnectView.xaml 的交互逻辑
    /// </summary>
    public partial class ConnectView : Window
    {
        public ConnectView(ConnectViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }

    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;

using 储能集装箱电池仓数据监测系统.View;
using 数据模型层.Entity;
using 数据模型层.Static;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IWindowService _windowService;
        [ObservableProperty]
        private object existView;

        public MainViewModel(IWindowService window)
        {
            _windowService = window;
            ExistView = _windowService.GetView<DeviceStateView>();
        }

        [RelayCommand]
        public void ShowDeviceView()
        {
            ExistView = _windowService.GetView<DeviceStateView>();
        }

        [RelayCommand]
        public void ShowAlarmView()
        {
            ExistView = _windowService.GetView<AlarmView>();
        }

        [RelayCommand]
        public void ShowOperationView()
        {
            if (UserSession.IsLogin && UserSession.CurrentUser.Type == UserType.Admin)//只有管理员才能打开操作界面
                ExistView = _windowService.GetView<OperateView>();
            else MessageBox.Show("需要管理员权限！");
        }

        [RelayCommand]
        public void ShowLogView()
        {
            ExistView = _windowService.GetView<OperationLogView>();
        }

        [RelayCommand]
        public void Connect() //打开连接界面窗口
        {
            _windowService.ShowConnectWindow();
            //WeakReferenceMessenger.Default.Send(new OpenWindowMessage("OpenConnectView"));
        }

        [RelayCommand]
        public void Login() //打开登录界面窗口
        {
            _windowService.ShowLoginWindow();
            //WeakReferenceMessenger.Default.Send(new OpenWindowMessage("OpenLoginView"));
        }

        [RelayCommand]
        public void Export() //导出日志文件
        { 

        }

        [RelayCommand]
        public void ShowStateMachineDemoView() //显示状态机演示视图
        {
            ExistView = _windowService.GetView<StateMachineDemoView>();
        }
    }
}

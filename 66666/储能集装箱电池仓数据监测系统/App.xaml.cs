using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog;

using System.Threading.Channels;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;
using 储能集装箱电池仓数据监测系统.Service;
using 储能集装箱电池仓数据监测系统.Services;
using 储能集装箱电池仓数据监测系统.View;
using 储能集装箱电池仓数据监测系统.ViewModel;
using 基础设施层.Interface;
using 基础设施层.Service;
using 数据模型层.Results;
using 设备通信层.Interface;

namespace 储能集装箱电池仓数据监测系统
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //private readonly Channel<ModbusReadResult> _readChannel = // 创建一个有界通道，限制队列长度，避免生产过快导致内存暴涨
        //    Channel.CreateBounded<ModbusReadResult>(new BoundedChannelOptions(100)
        //    {
        //        FullMode = BoundedChannelFullMode.Wait // 队列满时生产者等待，避免内存暴涨
        //    });
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //使用DI容器实现依赖注入
            var service = new ServiceCollection();
            //注册窗口
            service.AddTransient<MainView>();
            service.AddTransient<AlarmView>();
            service.AddTransient<ConnectView>();
            service.AddTransient<DeviceStateView>();
            service.AddTransient<LoginView>();
            service.AddTransient<OperateView>();
            service.AddTransient<OperationLogView>();
            service.AddTransient<StateMachineDemoView>();
            //注册ViewModel
            service.AddTransient<MainViewModel>();
            service.AddTransient<AlarmViewModel>();
            service.AddTransient<ConnectViewModel>();
            service.AddTransient<DeviceStateViewModel>();
            service.AddTransient<LoginViewModel>();
            service.AddTransient<OperationLogViewModel>();
            service.AddTransient<OperateViewModel>();

            //注册服务类
            service.AddSingleton<ISQLiteService, SQLiteService>();
            service.AddSingleton<IModbusCommunicationService,ModbusCommunicationService>();
            service.AddSingleton<IModbusService, ModbusService>();
            service.AddSingleton<IS7Service, S7Service>();
            service.AddSingleton<IWindowService, WindowService>();
            service.AddSingleton<IJsonSerializer, JsonHelper>();
            service.AddSingleton<ILogService,LogService>();
            //service.AddTransient<AlarmView>;
            //service.AddLogging(builder =>
            //{
            //    builder.ClearProviders();
            //    builder.SetMinimumLevel(LogLevel.Trace);
            //    //builder.AddNLog();  // 指定用 NLog
            //});

            //初始化操作
            var servicePovidor = service.BuildServiceProvider();
            var mainWindow = servicePovidor.GetRequiredService<MainView>();
            mainWindow.Show();

            // 注册关闭窗口的消息
            //WeakReferenceMessenger.Default.Register<CloseWindowMessage>(this, (recipient, msg) =>
            //{
            //    Application.Current.Dispatcher.Invoke(() =>
            //    {
            //        if (msg.Value == "CloseView") _window.Close();

            //    });
            //});

            //初始化数据库
            using (var db = new DbDataContext())
            {
                db.Database.EnsureCreated();
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            LogManager.Shutdown();  // 刷新并关闭 NLog
            base.OnExit(e);
        }
    }

}

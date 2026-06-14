
using Microsoft.Extensions.DependencyInjection;
using 储能集装箱电池仓数据监测系统.Interface;
using 储能集装箱电池仓数据监测系统.View;


namespace 储能集装箱电池仓数据监测系统.Service
{
    public class WindowService:IWindowService
    {
        private readonly IServiceProvider serviceProvider;
        public WindowService(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public void ShowConnectWindow()
        {
            var window = serviceProvider.GetRequiredService<ConnectView>();
            window.Show();
        }

        public void ShowLoginWindow()
        {
            var window = serviceProvider.GetRequiredService<LoginView>();
            window.Show();
        }

        //泛型函数，传入不同窗口类，获取不同窗口类
        public T GetView<T>()
        {
            return serviceProvider.GetRequiredService<T>();
        }
    }
}
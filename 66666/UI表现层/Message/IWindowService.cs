using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Interface
{
    public interface  IWindowService
    {
        T GetView<T>();
        public void ShowConnectWindow();
        public void ShowLoginWindow();
    }
}

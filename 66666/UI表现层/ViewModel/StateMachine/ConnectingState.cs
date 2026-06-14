using System;
using System.Threading;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 连接中状态
    /// 正在尝试建立与设备的连接
    /// </summary>
    public class ConnectingState : StateBase
    {
        public override string StateName => "连接中";
        public override string Description => "正在尝试连接设备...";

        private Thread _connectThread;

        public ConnectingState(StateMachineManager context) : base(context)
        {
        }

        protected override void ConfigureTransitions()
        {
            // 连接中状态可以转换到：已连接状态 或 断开状态
            AllowedTransitions.Add(typeof(ConnectedState));
            AllowedTransitions.Add(typeof(DisconnectedState));
        }

        public override void Enter()
        {
            base.Enter();
            _context.CurrentStatus = "正在连接...";
            _context.StatusColor = "Yellow";

            // 模拟连接过程
            _connectThread = new Thread(SimulateConnection);
            _connectThread.IsBackground = true;
            _connectThread.Start();
        }

        private void SimulateConnection()
        {
            // 模拟连接延迟（2秒）
            Thread.Sleep(2000);

            // 根据配置决定连接成功或失败
            if (_context.SimulateConnectionSuccess)
            {
                TransitionTo<ConnectedState>();
            }
            else
            {
                TransitionTo<DisconnectedState>();
            }
        }

        public override void Exit()
        {
            base.Exit();
            // 清理连接线程
            if (_connectThread != null && _connectThread.IsAlive)
            {
                _connectThread.Abort();
            }
        }
    }
}
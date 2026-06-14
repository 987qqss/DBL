using System;
using System.Threading;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 数据采集状态
    /// 正在从设备采集数据
    /// </summary>
    public class DataCollectingState : StateBase
    {
        public override string StateName => "数据采集";
        public override string Description => "正在采集设备数据...";

        private Thread _collectThread;
        private bool _isCollecting;

        public DataCollectingState(StateMachineManager context) : base(context)
        {
        }

        protected override void ConfigureTransitions()
        {
            // 数据采集状态可以转换到：已连接状态（暂停采集） 或 断开状态
            AllowedTransitions.Add(typeof(ConnectedState));
            AllowedTransitions.Add(typeof(DisconnectedState));
        }

        public override void Enter()
        {
            base.Enter();
            _context.CurrentStatus = "数据采集中...";
            _context.StatusColor = "Blue";
            _context.IsCollecting = true;
            _isCollecting = true;

            // 启动数据采集线程
            _collectThread = new Thread(CollectDataLoop);
            _collectThread.IsBackground = true;
            _collectThread.Start();
        }

        private void CollectDataLoop()
        {
            int counter = 0;
            while (_isCollecting)
            {
                // 模拟采集数据
                counter++;
                _context.CollectedData = $"采集数据 #{counter}: {DateTime.Now:HH:mm:ss}";
                _context.DataCount++;

                // 模拟采集间隔（1秒）
                Thread.Sleep(1000);
            }
        }

        public override void Exit()
        {
            base.Exit();
            _isCollecting = false;
            _context.IsCollecting = false;

            // 等待采集线程结束
            if (_collectThread != null && _collectThread.IsAlive)
            {
                _collectThread.Join();
            }
        }
    }
}
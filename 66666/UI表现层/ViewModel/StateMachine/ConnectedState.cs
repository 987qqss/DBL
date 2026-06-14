using System;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 已连接状态
    /// 设备连接成功，可以开始数据采集
    /// </summary>
    public class ConnectedState : StateBase
    {
        public override string StateName => "已连接";
        public override string Description => "设备连接成功，准备采集数据";

        public ConnectedState(StateMachineManager context) : base(context)
        {
        }

        protected override void ConfigureTransitions()
        {
            // 已连接状态可以转换到：数据采集状态 或 断开状态
            AllowedTransitions.Add(typeof(DataCollectingState));
            AllowedTransitions.Add(typeof(DisconnectedState));
        }

        public override void Enter()
        {
            base.Enter();
            _context.CurrentStatus = "设备已连接";
            _context.StatusColor = "Green";
            _context.IsConnected = true;
        }

        public override void Execute()
        {
            base.Execute();
            // 在已连接状态可以等待用户触发数据采集
        }

        public override void Exit()
        {
            base.Exit();
            _context.IsConnected = false;
        }
    }
}
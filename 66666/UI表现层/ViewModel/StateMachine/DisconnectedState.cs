using System;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 断开状态
    /// 设备连接断开或连接失败
    /// </summary>
    public class DisconnectedState : StateBase
    {
        public override string StateName => "断开";
        public override string Description => "设备连接断开";

        public DisconnectedState(StateMachineManager context) : base(context)
        {
        }

        protected override void ConfigureTransitions()
        {
            // 断开状态可以转换到：空闲状态 或 连接中状态
            AllowedTransitions.Add(typeof(IdleState));
            AllowedTransitions.Add(typeof(ConnectingState));
        }

        public override void Enter()
        {
            base.Enter();
            _context.CurrentStatus = "连接断开";
            _context.StatusColor = "Red";
            _context.IsConnected = false;
            _context.IsCollecting = false;
        }

        public override void Execute()
        {
            base.Execute();
            // 在断开状态可以等待用户重新连接
        }
    }
}
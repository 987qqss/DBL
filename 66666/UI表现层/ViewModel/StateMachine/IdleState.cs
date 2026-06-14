using System;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 空闲状态
    /// 系统启动后的初始状态，等待用户操作
    /// </summary>
    public class IdleState : StateBase
    {
        public override string StateName => "空闲";
        public override string Description => "系统就绪，等待连接设备";

        public IdleState(StateMachineManager context) : base(context)
        {
        }

        protected override void ConfigureTransitions()
        {
            // 空闲状态可以转换到连接中状态
            AllowedTransitions.Add(typeof(ConnectingState));
        }

        public override void Enter()
        {
            base.Enter();
            // 更新UI状态
            _context.CurrentStatus = "系统就绪";
            _context.StatusColor = "Gray";
        }
    }
}
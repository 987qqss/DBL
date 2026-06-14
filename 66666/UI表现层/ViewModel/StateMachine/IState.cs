using System;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 状态接口
    /// 定义状态的基本行为：进入、执行、退出
    /// </summary>
    public interface IState
    {
        /// <summary>
        /// 状态名称
        /// </summary>
        string StateName { get; }

        /// <summary>
        /// 状态描述
        /// </summary>
        string Description { get; }

        /// <summary>
        /// 进入状态时调用
        /// </summary>
        void Enter();

        /// <summary>
        /// 在状态中执行的逻辑
        /// </summary>
        void Execute();

        /// <summary>
        /// 退出状态时调用
        /// </summary>
        void Exit();

        /// <summary>
        /// 判断是否可以转换到指定状态
        /// </summary>
        /// <param name="nextState">目标状态类型</param>
        /// <returns>是否可以转换</returns>
        bool CanTransitionTo(Type nextState);
    }
}
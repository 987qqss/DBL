using System;
using System.Collections.Generic;
using System.Windows;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 状态基类
    /// 提供状态的默认实现和上下文管理
    /// </summary>
    public abstract class StateBase : IState
    {
        /// <summary>
        /// 状态机上下文（状态机管理器）
        /// </summary>
        protected readonly StateMachineManager _context;

        /// <summary>
        /// 状态名称
        /// </summary>
        public abstract string StateName { get; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// 允许转换到的状态类型列表
        /// </summary>
        protected List<Type> AllowedTransitions { get; } = new List<Type>();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">状态机上下文</param>
        protected StateBase(StateMachineManager context)
        {
            _context = context;
            ConfigureTransitions();
        }

        /// <summary>
        /// 配置允许的状态转换
        /// 子类重写此方法来定义可转换到的状态
        /// </summary>
        protected abstract void ConfigureTransitions();

        /// <summary>
        /// 进入状态
        /// 默认实现：输出日志
        /// </summary>
        public virtual void Enter()
        {
            _context.LogMessage($"进入状态: {StateName} - {Description}");
        }

        /// <summary>
        /// 执行状态逻辑
        /// 子类重写此方法实现具体业务逻辑
        /// </summary>
        public virtual void Execute()
        {
            // 默认空实现，子类按需重写
        }

        /// <summary>
        /// 退出状态
        /// 默认实现：输出日志
        /// </summary>
        public virtual void Exit()
        {
            _context.LogMessage($"退出状态: {StateName}");
        }

        /// <summary>
        /// 判断是否可以转换到指定状态
        /// </summary>
        /// <param name="nextState">目标状态类型</param>
        /// <returns>是否可以转换</returns>
        public bool CanTransitionTo(Type nextState)
        {
            return AllowedTransitions.Contains(nextState);
        }

        /// <summary>
        /// 触发状态转换
        /// </summary>
        /// <typeparam name="TState">目标状态类型</typeparam>
        protected void TransitionTo<TState>() where TState : IState
        {
            _context.TransitionTo<TState>();
        }
    }
}
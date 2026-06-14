using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;

namespace 储能集装箱电池仓数据监测系统.ViewModel.StateMachine
{
    /// <summary>
    /// 状态机管理器
    /// 负责管理状态转换、保存状态历史、提供状态机操作接口
    /// </summary>
    public partial class StateMachineManager : ObservableObject
    {
        #region 状态属性

        /// <summary>
        /// 当前状态
        /// </summary>
        private IState _currentState;

        /// <summary>
        /// 当前状态名称（用于UI绑定）
        /// </summary>
        [ObservableProperty]
        private string _currentStateName;

        /// <summary>
        /// 当前状态描述（用于UI绑定）
        /// </summary>
        [ObservableProperty]
        private string _currentStatus;

        /// <summary>
        /// 状态颜色（用于UI绑定：Gray/Yellow/Green/Blue/Red）
        /// </summary>
        [ObservableProperty]
        private string _statusColor;

        /// <summary>
        /// 是否已连接
        /// </summary>
        [ObservableProperty]
        private bool _isConnected;

        /// <summary>
        /// 是否正在采集数据
        /// </summary>
        [ObservableProperty]
        private bool _isCollecting;

        /// <summary>
        /// 采集到的数据（用于UI绑定）
        /// </summary>
        [ObservableProperty]
        private string _collectedData;

        /// <summary>
        /// 采集数据计数（用于UI绑定）
        /// </summary>
        [ObservableProperty]
        private int _dataCount;

        /// <summary>
        /// 状态转换日志（用于UI绑定）
        /// </summary>
        [ObservableProperty]
        private List<string> _stateLogs = new List<string>();

        /// <summary>
        /// 是否模拟连接成功（用于测试）
        /// </summary>
        public bool SimulateConnectionSuccess { get; set; } = true;

        #endregion

        #region 状态实例缓存

        private readonly Dictionary<Type, IState> _stateCache = new Dictionary<Type, IState>();

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public StateMachineManager()
        {
            // 初始化状态缓存
            InitializeStateCache();

            // 设置初始状态为空闲状态
            TransitionTo<IdleState>();
        }

        /// <summary>
        /// 初始化状态缓存
        /// </summary>
        private void InitializeStateCache()
        {
            _stateCache[typeof(IdleState)] = new IdleState(this);
            _stateCache[typeof(ConnectingState)] = new ConnectingState(this);
            _stateCache[typeof(ConnectedState)] = new ConnectedState(this);
            _stateCache[typeof(DataCollectingState)] = new DataCollectingState(this);
            _stateCache[typeof(DisconnectedState)] = new DisconnectedState(this);
        }

        /// <summary>
        /// 转换到指定状态
        /// </summary>
        /// <typeparam name="TState">目标状态类型</typeparam>
        public void TransitionTo<TState>() where TState : IState
        {
            Type targetStateType = typeof(TState);

            // 检查当前状态是否可以转换到目标状态
            if (_currentState != null && !_currentState.CanTransitionTo(targetStateType))
            {
                LogMessage($"错误：无法从 {_currentState.StateName} 转换到 {GetStateName(targetStateType)}");
                return;
            }

            // 退出当前状态
            _currentState?.Exit();

            // 获取目标状态实例
            IState targetState = _stateCache[targetStateType];

            // 更新当前状态
            _currentState = targetState;
            CurrentStateName = _currentState.StateName;

            // 进入目标状态
            _currentState.Enter();
        }

        /// <summary>
        /// 获取状态名称
        /// </summary>
        private string GetStateName(Type stateType)
        {
            if (_stateCache.TryGetValue(stateType, out IState state))
            {
                return state.StateName;
            }
            return stateType.Name;
        }

        /// <summary>
        /// 添加日志消息
        /// </summary>
        /// <param name="message">消息内容</param>
        public void LogMessage(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            StateLogs.Insert(0, logEntry);

            // 限制日志数量
            if (StateLogs.Count > 50)
            {
                StateLogs.RemoveRange(50, StateLogs.Count - 50);
            }
        }

        /// <summary>
        /// 触发连接操作
        /// </summary>
        public void Connect()
        {
            TransitionTo<ConnectingState>();
        }

        /// <summary>
        /// 触发断开操作
        /// </summary>
        public void Disconnect()
        {
            TransitionTo<DisconnectedState>();
        }

        /// <summary>
        /// 触发开始采集操作
        /// </summary>
        public void StartCollecting()
        {
            TransitionTo<DataCollectingState>();
        }

        /// <summary>
        /// 触发停止采集操作
        /// </summary>
        public void StopCollecting()
        {
            TransitionTo<ConnectedState>();
        }

        /// <summary>
        /// 重置状态机
        /// </summary>
        public void Reset()
        {
            DataCount = 0;
            CollectedData = string.Empty;
            TransitionTo<IdleState>();
        }
    }
}
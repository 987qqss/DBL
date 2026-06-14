using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using 储能集装箱电池仓数据监测系统.ViewModel.StateMachine;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    /// <summary>
    /// 状态机演示视图模型
    /// 提供状态机操作命令和状态展示
    /// </summary>
    public partial class StateMachineDemoViewModel : ObservableObject
    {
        /// <summary>
        /// 状态机管理器实例
        /// </summary>
        public StateMachineManager StateMachine { get; }

        /// <summary>
        /// 是否模拟连接成功
        /// </summary>
        [ObservableProperty]
        private bool _simulateSuccess = true;

        /// <summary>
        /// 状态转换提示信息
        /// </summary>
        [ObservableProperty]
        private string _transitionHint;

        public StateMachineDemoViewModel()
        {
            StateMachine = new StateMachineManager();
            UpdateTransitionHint();
        }

        #region 命令

        /// <summary>
        /// 连接命令
        /// </summary>
        [RelayCommand]
        public void ConnectCommand()
        {
            StateMachine.SimulateConnectionSuccess = SimulateSuccess;
            StateMachine.Connect();
            UpdateTransitionHint();
        }

        /// <summary>
        /// 断开命令
        /// </summary>
        [RelayCommand]
        public void DisconnectCommand()
        {
            StateMachine.Disconnect();
            UpdateTransitionHint();
        }

        /// <summary>
        /// 开始采集命令
        /// </summary>
        [RelayCommand]
        public void StartCollectCommand()
        {
            StateMachine.StartCollecting();
            UpdateTransitionHint();
        }

        /// <summary>
        /// 停止采集命令
        /// </summary>
        [RelayCommand]
        public void StopCollectCommand()
        {
            StateMachine.StopCollecting();
            UpdateTransitionHint();
        }

        /// <summary>
        /// 重置命令
        /// </summary>
        [RelayCommand]
        public void ResetCommand()
        {
            StateMachine.Reset();
            UpdateTransitionHint();
        }

        #endregion

        /// <summary>
        /// 更新状态转换提示
        /// </summary>
        private void UpdateTransitionHint()
        {
            switch (StateMachine.CurrentStateName)
            {
                case "空闲":
                    TransitionHint = "下一步：点击「连接」按钮开始连接设备";
                    break;
                case "连接中":
                    TransitionHint = "正在连接设备...请稍候";
                    break;
                case "已连接":
                    TransitionHint = "下一步：点击「开始采集」按钮开始采集数据，或点击「断开」断开连接";
                    break;
                case "数据采集":
                    TransitionHint = "正在采集数据...点击「停止采集」暂停或「断开」断开连接";
                    break;
                case "断开":
                    TransitionHint = "连接已断开，点击「连接」重新连接";
                    break;
                default:
                    TransitionHint = string.Empty;
                    break;
            }
        }
    }
}

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace 储能集装箱电池仓数据监测系统.Message
{
    class OpenWindowMessage:ValueChangedMessage<string>
    {
        public OpenWindowMessage(string window) :base(window) { }
    }

    class CloseWindowMessage : ValueChangedMessage<string>
    {
        public CloseWindowMessage(string window) : base(window) { }
    }
}

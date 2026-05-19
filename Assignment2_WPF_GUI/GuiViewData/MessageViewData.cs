using UseCase;

namespace Assignment2_WPF_GUI.GuiViewData
{
    public class MessageViewData : IViewData
    {
        public string Message { get; }

        public MessageViewData(string message)
        {
            Message = message;
        }
    }
}
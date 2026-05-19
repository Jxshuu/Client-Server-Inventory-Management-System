using Assignment2_WPF_GUI.GuiViewData;
using DTOs;
using UseCase;

namespace Assignment2_WPF_GUI.GuiPresenters
{
    public class GuiMessagePresenter : AbstractPresenter
    {
        public override IViewData ViewData
        {
            get
            {
                MessageDTO message = (MessageDTO)DataToPresent;
                return new MessageViewData(message.Message);
            }
        }
    }
}
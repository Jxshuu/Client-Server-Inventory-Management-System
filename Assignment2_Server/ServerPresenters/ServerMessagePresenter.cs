using DTOs;
using UseCase;

namespace Assignment2_Server.ServerPresenters
{
    public class ServerMessagePresenter : AbstractPresenter
    {
        public string Message { get; private set; } = "";

        public override IViewData ViewData
        {
            get
            {
                MessageDTO message = (MessageDTO)DataToPresent;

                Message = message.Message;

                return null;
            }
        }
    }
}
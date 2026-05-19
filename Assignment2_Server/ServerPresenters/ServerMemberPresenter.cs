using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_Server.ServerPresenters
{
    public class ServerMembersPresenter : AbstractPresenter
    {
        public List<MemberDTO> Members { get; private set; } = new List<MemberDTO>();

        public override IViewData ViewData
        {
            get
            {
                MemberDTO_List memberList = (MemberDTO_List)DataToPresent;

                Members = memberList.List;

                return null;
            }
        }
    }
}
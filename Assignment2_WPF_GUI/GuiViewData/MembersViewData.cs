using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_WPF_GUI.GuiViewData
{
    public class MembersViewData : IViewData
    {
        public List<MemberDTO> Members { get; }

        public MembersViewData(List<MemberDTO> members)
        {
            Members = members;
        }
    }
}
using Assignment2_WPF_GUI.GuiViewData;
using DTOs;
using UseCase;

namespace Assignment2_WPF_GUI.GuiPresenters
{
    public class GuiMembersPresenter : AbstractPresenter
    {
        public override IViewData ViewData
        {
            get
            {
                MemberDTO_List members = (MemberDTO_List)DataToPresent;
                return new MembersViewData(members.List);
            }
        }
    }
}
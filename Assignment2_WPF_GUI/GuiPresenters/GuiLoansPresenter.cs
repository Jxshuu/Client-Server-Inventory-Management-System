using Assignment2_WPF_GUI.GuiViewData;
using DTOs;
using UseCase;

namespace Assignment2_WPF_GUI.GuiPresenters
{
    public class GuiLoansPresenter : AbstractPresenter
    {
        public override IViewData ViewData
        {
            get
            {
                LoanDTO_List loans = (LoanDTO_List)DataToPresent;
                return new LoansViewData(loans.List);
            }
        }
    }
}
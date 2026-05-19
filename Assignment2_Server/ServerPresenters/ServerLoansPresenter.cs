using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_Server.ServerPresenters
{
    public class ServerLoansPresenter : AbstractPresenter
    {
        public List<LoanDTO> Loans { get; private set; } = new List<LoanDTO>();

        public override IViewData ViewData
        {
            get
            {
                LoanDTO_List loanList = (LoanDTO_List)DataToPresent;

                Loans = loanList.List;

                return null;
            }
        }
    }
}
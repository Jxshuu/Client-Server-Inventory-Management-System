using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_WPF_GUI.GuiViewData
{
    public class LoansViewData : IViewData
    {
        public List<LoanDTO> Loans { get; }

        public LoansViewData(List<LoanDTO> loans)
        {
            Loans = loans;
        }
    }
}
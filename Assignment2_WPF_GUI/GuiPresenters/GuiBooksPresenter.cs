using Assignment2_WPF_GUI.GuiViewData;
using DTOs;
using UseCase;

namespace Assignment2_WPF_GUI.GuiPresenters
{
    public class GuiBooksPresenter : AbstractPresenter
    {
        public override IViewData ViewData
        {
            get
            {
                BookDTO_List books = (BookDTO_List)DataToPresent;
                return new BooksViewData(books.List);
            }
        }
    }
}
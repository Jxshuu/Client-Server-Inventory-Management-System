using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_Server.ServerPresenters
{
    public class ServerBooksPresenter : AbstractPresenter
    {
        public List<BookDTO> Books { get; private set; } = new List<BookDTO>();

        public override IViewData ViewData
        {
            get
            {
                BookDTO_List bookList = (BookDTO_List)DataToPresent;

                Books = bookList.List;

                return null;
            }
        }
    }
}
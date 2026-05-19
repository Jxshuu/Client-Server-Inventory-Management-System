using DTOs;
using System.Collections.Generic;
using UseCase;

namespace Assignment2_WPF_GUI.GuiViewData
{
    public class BooksViewData : IViewData
    {
        public List<BookDTO> Books { get; }

        public BooksViewData(List<BookDTO> books)
        {
            Books = books;
        }
    }
}
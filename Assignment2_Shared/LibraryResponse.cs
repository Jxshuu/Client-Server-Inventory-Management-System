using System.Collections.Generic;

namespace Assignment2_Shared
{
    public class LibraryResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public List<BookData> Books { get; set; } = new List<BookData>();

        public List<MemberData> Members { get; set; } = new List<MemberData>();

        public List<LoanData> Loans { get; set; } = new List<LoanData>();
    }
}
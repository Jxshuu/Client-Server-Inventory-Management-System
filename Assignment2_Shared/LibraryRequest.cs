namespace Assignment2_Shared
{
    public class LibraryRequest
    {
        public string RequestType { get; set; } = "";

        public int BookId { get; set; }

        public int MemberId { get; set; }

        public int LoanId { get; set; }
    }
}
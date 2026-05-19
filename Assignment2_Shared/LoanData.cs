namespace Assignment2_Shared
{
    public class LoanData
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public string BookTitle { get; set; } = "";

        public int MemberId { get; set; }

        public string MemberName { get; set; } = "";

        public string LoanDate { get; set; } = "";

        public string DueDate { get; set; } = "";

        public int NumberOfRenewals { get; set; }
    }
}
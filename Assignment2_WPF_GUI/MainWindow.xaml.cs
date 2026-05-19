using Assignment2_WPF_GUI.GuiPresenters;
using Assignment2_WPF_GUI.GuiViewData;
using Assignment2_WPF_GUI.ServerConnection;
using Controllers;
using DTOs;
using System.Windows;

namespace Assignment2_WPF_GUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshAllData();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshAllData();
            StatusTextBlock.Text = "Data refreshed.";
        }

        private void RefreshAllData()
        {
            LoadBooks();
            LoadMembers();
            LoadLoans();
        }

        private void LoadBooks()
        {
            ViewAllBooksController controller =
                new ViewAllBooksController(new GuiBooksPresenter());

            BooksViewData viewData =
                (BooksViewData)controller.Execute();

            BooksListBox.ItemsSource = viewData.Books;
        }

        private void LoadMembers()
        {
            ViewAllMembersController controller =
                new ViewAllMembersController(new GuiMembersPresenter());

            MembersViewData viewData =
                (MembersViewData)controller.Execute();

            MembersListBox.ItemsSource = viewData.Members;
        }

        private void LoadLoans()
        {
            ViewCurrentLoansController controller =
                new ViewCurrentLoansController(new GuiLoansPresenter());

            LoansViewData viewData =
                (LoansViewData)controller.Execute();

            LoansDataGrid.ItemsSource = viewData.Loans;
        }

        private void BorrowBook_Click(object sender, RoutedEventArgs e)
        {
            BookDTO selectedBook = BooksListBox.SelectedItem as BookDTO;
            MemberDTO selectedMember = MembersListBox.SelectedItem as MemberDTO;

            if (selectedBook == null || selectedMember == null)
            {
                StatusTextBlock.Text = "Select a book and a member first.";
                return;
            }

            BorrowBookController controller =
                new BorrowBookController(
                    selectedMember.ID,
                    selectedBook.Id,
                    new GuiMessagePresenter());

            MessageViewData viewData =
                (MessageViewData)controller.Execute();

            StatusTextBlock.Text = viewData.Message;

            RefreshAllData();
        }

        private void RenewLoan_Click(object sender, RoutedEventArgs e)
        {
            LoanDTO selectedLoan = LoansDataGrid.SelectedItem as LoanDTO;

            if (selectedLoan == null)
            {
                StatusTextBlock.Text = "Select a loan first.";
                return;
            }

            RenewLoanController controller =
                new RenewLoanController(
                    selectedLoan.Member.ID,
                    selectedLoan.Book.Id,
                    new GuiMessagePresenter());

            MessageViewData viewData =
                (MessageViewData)controller.Execute();

            StatusTextBlock.Text = viewData.Message;

            RefreshAllData();
        }

        private void ReturnBook_Click(object sender, RoutedEventArgs e)
        {
            LoanDTO selectedLoan = LoansDataGrid.SelectedItem as LoanDTO;

            if (selectedLoan == null)
            {
                StatusTextBlock.Text = "Select a loan first.";
                return;
            }

            ReturnBookController controller =
                new ReturnBookController(
                    selectedLoan.Member.ID,
                    selectedLoan.Book.Id,
                    new GuiMessagePresenter());

            MessageViewData viewData =
                (MessageViewData)controller.Execute();

            StatusTextBlock.Text = viewData.Message;

            RefreshAllData();
        }

        private async void TestServer_Click(object sender, RoutedEventArgs e)
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            string response = await client.SendMessageAsync("Hello server");

            StatusTextBlock.Text = response;
        }

        private void InitialiseDatabase_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "This will reset the database. Continue?",
                "Initialise Database",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            InitialiseDatabaseController controller =
                new InitialiseDatabaseController(new GuiMessagePresenter());

            MessageViewData viewData =
                (MessageViewData)controller.Execute();

            StatusTextBlock.Text = viewData.Message;

            RefreshAllData();
        }
    }
}
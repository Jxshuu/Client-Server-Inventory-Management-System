using Assignment2_WPF_GUI.GuiPresenters;
using Assignment2_WPF_GUI.GuiViewData;
using Assignment2_WPF_GUI.ServerConnection;
using Assignment2_Shared;
using Controllers;
using DTOs;
using System.Windows;
using System.Threading.Tasks;

namespace Assignment2_WPF_GUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async Task RefreshAllData()
                {
                    await LoadBooksFromServer();
                    await LoadMembersFromServer();
                    await LoadLoansFromServer();
                }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshAllData();
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshAllData();
            StatusTextBlock.Text = "Data refreshed from server.";
        }

        private async Task LoadBooksFromServer()
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewBooks"
            });

            BooksListBox.ItemsSource = response.Books;
        }

        private async Task LoadMembersFromServer()
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewMembers"
            });

            MembersListBox.ItemsSource = response.Members;
        }

        private async Task LoadLoansFromServer()
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewLoans"
            });

            LoansDataGrid.ItemsSource = response.Loans;
        }

        private async void BorrowBook_Click(object sender, RoutedEventArgs e)
        {
            BookData selectedBook = BooksListBox.SelectedItem as BookData;
            MemberData selectedMember = MembersListBox.SelectedItem as MemberData;

            if (selectedBook == null || selectedMember == null)
            {
                StatusTextBlock.Text = "Select a book and a member first.";
                return;
            }

            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "BorrowBook",
                BookId = selectedBook.Id,
                MemberId = selectedMember.Id
            });

            StatusTextBlock.Text = response.Message;

            await RefreshAllData();
        }

        private async void RenewLoan_Click(object sender, RoutedEventArgs e)
        {
            LoanData selectedLoan = LoansDataGrid.SelectedItem as LoanData;

            if (selectedLoan == null)
            {
                StatusTextBlock.Text = "Select a loan first.";
                return;
            }

            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "RenewLoan",
                BookId = selectedLoan.BookId,
                MemberId = selectedLoan.MemberId,
                LoanId = selectedLoan.Id
            });

            StatusTextBlock.Text = response.Message;

            await RefreshAllData();
        }

        private async void ReturnBook_Click(object sender, RoutedEventArgs e)
        {
            LoanData selectedLoan = LoansDataGrid.SelectedItem as LoanData;

            if (selectedLoan == null)
            {
                StatusTextBlock.Text = "Select a loan first.";
                return;
            }

            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ReturnBook",
                BookId = selectedLoan.BookId,
                MemberId = selectedLoan.MemberId,
                LoanId = selectedLoan.Id
            });

            StatusTextBlock.Text = response.Message;

            await RefreshAllData();
        }

        private async void TestServer_Click(object sender, RoutedEventArgs e)
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryRequest request = new LibraryRequest
            {
                RequestType = "Test"
            };

            LibraryResponse response = await client.SendRequestAsync(request);

            StatusTextBlock.Text = response.Message;
        }

        private async void TestViewBooks_Click(object sender, RoutedEventArgs e)
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewBooks"
            });

            BooksListBox.ItemsSource = response.Books;

            StatusTextBlock.Text = response.Message;
        }

        private async void TestViewMembers_Click(object sender, RoutedEventArgs e)
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewMembers"
            });

            MembersListBox.ItemsSource = response.Members;

            StatusTextBlock.Text = response.Message;
        }

        private async void TestViewLoans_Click(object sender, RoutedEventArgs e)
        {
            LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

            LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
            {
                RequestType = "ViewLoans"
            });

            LoansDataGrid.ItemsSource = response.Loans;

            StatusTextBlock.Text = response.Message;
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
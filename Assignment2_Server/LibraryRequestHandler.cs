using Assignment2_Shared;
using Assignment2_Server.ServerPresenters;
using Controllers;
using System;

namespace Assignment2_Server
{
    public class LibraryRequestHandler
    {
        private readonly object databaseLock = new object();
        public LibraryResponse HandleRequest(LibraryRequest request)
        {
            if (request.RequestType == "Test")
            {
                return new LibraryResponse
                {
                    Success = true,
                    Message = "Server received request type: Test"
                };
            }

            if (request.RequestType == "BorrowBook")
            {
                return BorrowBook(request);
            }

            if (request.RequestType == "RenewLoan")
            {
                return RenewLoan(request);
            }

            if (request.RequestType == "ReturnBook")
            {
                return ReturnBook(request);
            }

            if (request.RequestType == "ViewBooks")
            {
                return ViewBooks();
            }

            if (request.RequestType == "ViewMembers")
            {
                return ViewMembers();
            }

            if (request.RequestType == "ViewLoans")
            {
                return ViewLoans();
            }

            if (request.RequestType == "InitialiseDatabase")
            {
                return InitialiseDatabase();
            }

            return new LibraryResponse
            {
                Success = false,
                Message = "Unknown request type: " + request.RequestType
            };
        }

        private LibraryResponse BorrowBook(LibraryRequest request)
        {
            lock (databaseLock)
            {
                ServerMessagePresenter presenter = new ServerMessagePresenter();

                BorrowBookController controller = new BorrowBookController(
                    request.MemberId,
                    request.BookId,
                    presenter);

                controller.Execute();

                _ = presenter.ViewData;

                return new LibraryResponse
                {
                    Success = true,
                    Message = presenter.Message
                };
            }
        }

        private LibraryResponse RenewLoan(LibraryRequest request)
        {
            lock (databaseLock)
            {
                ServerMessagePresenter presenter = new ServerMessagePresenter();

                RenewLoanController controller = new RenewLoanController(
                    request.MemberId,
                    request.BookId,
                    presenter);

                controller.Execute();

                _ = presenter.ViewData;

                return new LibraryResponse
                {
                    Success = true,
                    Message = presenter.Message
                };
            }
        }

        private LibraryResponse ReturnBook(LibraryRequest request)
        {
            lock (databaseLock)
            {
                ServerMessagePresenter presenter = new ServerMessagePresenter();

                ReturnBookController controller = new ReturnBookController(
                    request.MemberId,
                    request.BookId,
                    presenter);

                controller.Execute();

                _ = presenter.ViewData;

                return new LibraryResponse
                {
                    Success = true,
                    Message = presenter.Message
                };
            }
        }

        private LibraryResponse ViewBooks()
        {
            ServerBooksPresenter presenter = new ServerBooksPresenter();

            ViewAllBooksController controller = new ViewAllBooksController(presenter);

            controller.Execute();

            _ = presenter.ViewData;

            LibraryResponse response = new LibraryResponse
            {
                Success = true,
                Message = "Books loaded from server."
            };

            foreach (var book in presenter.Books)
            {
                response.Books.Add(new BookData
                {
                    Id = book.Id,
                    Title = book.Title
                });
            }

            return response;
        }

        private LibraryResponse ViewMembers()
        {
            ServerMembersPresenter presenter = new ServerMembersPresenter();

            ViewAllMembersController controller = new ViewAllMembersController(presenter);

            controller.Execute();

            _ = presenter.ViewData;

            LibraryResponse response = new LibraryResponse
            {
                Success = true,
                Message = "Members loaded from server."
            };

            foreach (var member in presenter.Members)
            {
                response.Members.Add(new MemberData
                {
                    Id = member.ID,
                    Name = member.Name
                });
            }

            return response;
        }

        private LibraryResponse ViewLoans()
        {
            ServerLoansPresenter presenter = new ServerLoansPresenter();

            ViewCurrentLoansController controller = new ViewCurrentLoansController(presenter);

            controller.Execute();

            _ = presenter.ViewData;

            LibraryResponse response = new LibraryResponse
            {
                Success = true,
                Message = "Loans loaded from server."
            };

            foreach (var loan in presenter.Loans)
            {
                response.Loans.Add(new LoanData
                {
                    Id = loan.ID,
                    BookId = loan.Book.Id,
                    BookTitle = loan.Book.Title,
                    MemberId = loan.Member.ID,
                    MemberName = loan.Member.Name,
                    LoanDate = loan.LoanDate.ToString(),
                    DueDate = loan.DueDate.ToString(),
                    NumberOfRenewals = loan.NumberOfRenewals
                });
            }

            return response;
        }

        private LibraryResponse InitialiseDatabase()
        {
            lock (databaseLock)
            {
                ServerMessagePresenter presenter = new ServerMessagePresenter();

                InitialiseDatabaseController controller =
                    new InitialiseDatabaseController(presenter);

                controller.Execute();

                _ = presenter.ViewData;

                return new LibraryResponse
                {
                    Success = true,
                    Message = presenter.Message
                };
            }
        }
    }
}
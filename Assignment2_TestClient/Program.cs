using Assignment2_Shared;
using Assignment2_TestClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

Console.WriteLine("Automatic test client started.");

LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

List<Task> tasks = new List<Task>();

for (int i = 1; i <= 100; i++)
{
    tasks.Add(SendViewBooksRequest(client, i));
    tasks.Add(SendViewMembersRequest(client, i));
    tasks.Add(SendViewLoansRequest(client, i));
}

await Task.WhenAll(tasks);

Console.WriteLine("Read-only rapid requests finished.");
Console.WriteLine("Starting write request test...");

List<Task> writeTasks = new List<Task>();

for (int i = 1; i <= 10; i++)
{
    writeTasks.Add(SendBorrowRequest(i));
    writeTasks.Add(SendRenewRequest(i));
    writeTasks.Add(SendReturnRequest(i));
}

await Task.WhenAll(writeTasks);

Console.WriteLine("Write request test finished.");

Console.WriteLine("Automatic test client finished.");
Console.ReadLine();

static async Task SendViewBooksRequest(LibraryServerClient client, int number)
{
    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "ViewBooks"
    });

    Console.WriteLine(number + " ViewBooks: " + response.Success);
}

static async Task SendViewMembersRequest(LibraryServerClient client, int number)
{
    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "ViewMembers"
    });

    Console.WriteLine(number + " ViewMembers: " + response.Success);
}

static async Task SendViewLoansRequest(LibraryServerClient client, int number)
{
    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "ViewLoans"
    });

    Console.WriteLine(number + " ViewLoans: " + response.Success);
}

static async Task SendBorrowRequest(int number)
{
    LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "BorrowBook",
        BookId = 1,
        MemberId = 1
    });

    Console.WriteLine(number + " BorrowBook: " + response.Message);
}

static async Task SendRenewRequest(int number)
{
    LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "RenewLoan",
        BookId = 1,
        MemberId = 1
    });

    Console.WriteLine(number + " RenewLoan: " + response.Message);
}

static async Task SendReturnRequest(int number)
{
    LibraryServerClient client = new LibraryServerClient("127.0.0.1", 5000);

    LibraryResponse response = await client.SendRequestAsync(new LibraryRequest
    {
        RequestType = "ReturnBook",
        BookId = 1,
        MemberId = 1
    });

    Console.WriteLine(number + " ReturnBook: " + response.Message);
}
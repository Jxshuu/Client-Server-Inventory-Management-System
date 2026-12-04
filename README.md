# Client-Server Library Management System

A C# library management application that extends an existing console-based system into a multi-tier client-server application with a WPF desktop interface, a dedicated TCP server and a MySQL database.

Developed as part of my Computer Science degree at the University of Staffordshire, this project focused on applying clean architecture principles, separating responsibilities between application components and handling concurrent client requests.

## Features

- View available library records, members and current loans.
- Borrow and return books and renew existing loans.
- Initialise the database with sample books and members.
- Communicate between the desktop client and server using JSON over TCP.
- Handle multiple client connections using asynchronous programming and a server-side request queue.
- Protect database-changing operations using synchronisation locks.
- Test core business logic through automated unit tests and exercise concurrent requests through a separate test client.

## Technologies

| Technology | Purpose |
| --- | --- |
| C# / .NET 6 and .NET 8 | Application and business logic |
| WPF / XAML | Windows desktop interface |
| TCP sockets / JSON | Client-server communication |
| MySQL | Persistent storage for books, members and loans |
| Tasks, async/await, BlockingCollection | Asynchronous communication and request processing |
| MSTest / Moq | Unit testing and mocking dependencies |
| Coverlet | Code coverage collection |
| Git | Version control |

## System architecture

```mermaid
flowchart TD
    A[WPF desktop client] <-->|TCP / JSON| B[Library server]
    T[Console test client] <-->|TCP / JSON| B
    B --> C[Request queue]
    C --> D[Request handler]
    D --> E[Controllers and use cases]
    E --> F[Database gateway]
    F <--> G[(MySQL database)]
```

The client handles user interaction, while the server receives requests and delegates operations to the existing business logic. Shared request and response models provide a consistent format for communication. The database gateway separates persistence from the application's use cases.

### Concurrency

The server accepts client connections and handles them using separate tasks. Incoming requests are added to a thread-safe `BlockingCollection` queue, which a dedicated worker processes sequentially. Each client awaits the response associated with its request. Locks are also used around database-changing operations.

The WPF client uses `async` and `await` for network requests to avoid blocking the user interface while waiting for the server.

## Repository structure

| Project | Responsibility |
| --- | --- |
| `Assignment2_WPF_GUI` | WPF desktop interface and asynchronous server connection |
| `Assignment2_Server` | TCP listener, request queue, request handling and server presenters |
| `Assignment2_Shared` | Shared request, response and data models |
| `Assignment2_StartingPoint` | Original console application, domain entities, controllers, use cases and database gateway |
| `Assignment2_StartingPoint_Tests` | Automated entity and use-case tests |
| `Assignment2_TestClient` | Console client for exercising concurrent server requests |

## Getting started

### Prerequisites

- Windows (required for WPF)
- Visual Studio 2022 with the .NET desktop development workload
- .NET 8 SDK and .NET 6 runtime for the original test project
- A local MySQL server, such as one provided by XAMPP

### Local setup

1. Clone or download this repository and open `Assignment2_StartingPoint.sln` in Visual Studio.
2. Restore NuGet packages and build the solution.
3. Create an empty local MySQL database named `cc_cp`.
4. Check the connection settings in `Assignment2_StartingPoint/MySQL_DatabaseGateway/DatabaseConnectionPool.cs`. The original coursework configuration uses a local root account. Adjust it for your development environment and do not commit real credentials.
5. Start `Assignment2_Server`. The server listens on port `5000`.
6. Start `Assignment2_WPF_GUI`. The client connects to `127.0.0.1:5000`.
7. Select **Initialise Database** in the GUI to create the tables and sample records, then use **Refresh** if needed.

> **Warning:** Initialise Database drops and recreates the library tables. Only use it with a disposable development database.

## Testing

The repository includes 16 MSTest unit tests covering book availability, borrowing and returning behaviour, loan renewal limits and borrowing use-case outcomes. Moq is used to isolate dependencies in the use-case tests.

Run the unit tests from Visual Studio's Test Explorer or from the repository root:

```bash
dotnet test Assignment2_StartingPoint_Tests/Assignment2_StartingPoint_Tests.csproj
```

To collect code coverage:

```bash
dotnet test Assignment2_StartingPoint_Tests/Assignment2_StartingPoint_Tests.csproj --collect:"XPlat Code Coverage"
```

The separate `Assignment2_TestClient` project sends 300 read requests followed by 30 write requests to exercise concurrent connections and server-side queue processing. Start the server and initialise a disposable database before running this client, as it performs borrowing, renewal and return operations.

## Development focus

The main focus of this project was extending an existing codebase rather than rebuilding the application from scratch. It provided practical experience in:

- Refactoring a console-based application into a multi-tier system.
- Maintaining separation of concerns across the user interface, business logic and persistence layers.
- Designing communication between independent application components.
- Managing concurrent connections and shared resources.
- Testing and debugging software across multiple layers.

## Project status and future improvements

This is an academic project intended for local development and demonstration, rather than a production deployment. Potential improvements include externalising database and network configuration, adding authentication and encrypted communication, improving error handling, updating legacy .NET dependencies and expanding integration tests.

## Author

Joshua Broadstock — Computer Science degree project.

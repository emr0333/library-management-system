# Library Management System

A web-based library management system developed with ASP.NET Core MVC and Entity Framework Core.

This project allows a library admin or staff member to manage members, authors, book types, books, and borrowing operations through a clean web interface.

## Project Purpose

The purpose of this project is to create a simple but functional library management system using a layered architecture.

The system focuses on basic library operations such as managing books, members, authors, book types, borrowing records, and return operations.

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server LocalDB
- Bootstrap
- Razor Views
- Layered Architecture
- Repository Pattern
- Service Layer

## Main Features

- Dashboard with system statistics
- Member management
- Author management
- Book type management
- Book management
- Book search by name
- Borrowing books
- Returning books
- Active and returned borrowing status
- Fine calculation for late returns
- Basic business rule validations

## Project Structure

The project is organized using a layered architecture.

```text
StajLibrarySystem
├── StajLibrarySystem.Web
│   ├── Controllers
│   ├── Views
│   ├── wwwroot
│   ├── Program.cs
│   └── appsettings.json
│
├── StajLibrarySystem.Business
│   └── Services
│
├── StajLibrarySystem.DataAccess
│   ├── Repositories
│   ├── Migrations
│   └── AppDbContext.cs
│
├── StajLibrarySystem.Entities
│   └── Entity classes
│
├── Screenshots
│
├── README.md
└── StajLibrarySystem.Web.sln
```

## Architecture

This project follows a layered architecture.

- **Entities Layer** contains the main data models such as Book, Member, Author, BookType, and Borrowing.
- **DataAccess Layer** contains the database context, repositories, and Entity Framework Core operations.
- **Business Layer** contains services and business rules.
- **Web Layer** contains controllers, Razor views, and the user interface.

This structure separates responsibilities and makes the project easier to maintain, test, and extend.

## Screenshots

### Dashboard

![Dashboard](Screenshots/dashboard.png)

### Members Page

![Members Page](Screenshots/members-list.png)

### Authors Page

![Authors Page](Screenshots/author-list.png)

### Book Types Page

![Book Types Page](Screenshots/book-types.png)

### Books Page

![Books Page](Screenshots/books-list.png)

### Borrowings Page

![Borrowings Page](Screenshots/borrowings-list.png)


## How to Run

### Prerequisites

Before running the project, make sure the following tools are installed:

- Visual Studio
- .NET SDK
- SQL Server LocalDB

### Installation

1. Clone the repository.

```bash
git clone https://github.com/your-username/library-management-system.git
```

2. Open the solution file in Visual Studio.

```text
StajLibrarySystem.Web.sln
```

3. Check the connection string in `appsettings.json`.

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StajLibrarySystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

4. Open Package Manager Console in Visual Studio.

```text
Tools → NuGet Package Manager → Package Manager Console
```

5. Select `StajLibrarySystem.DataAccess` as the default project in Package Manager Console.

6. Run the following command to create the database:

```powershell
Update-Database
```

7. Set `StajLibrarySystem.Web` as the startup project.

8. Run the project.

The application will start in the browser and the dashboard page will be displayed.
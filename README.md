# Library Management System — ASP.NET MVC

Full solution covering all assignment modules: Authentication, Book Management (Admin),
Borrowing Management (Student), File Upload, and the 3 required LINQ JOIN queries.

## Setup Steps

1. **Create the database**
   - Open SQL Server Management Studio.
   - Run `Database_Backup.sql` (creates `LibraryDB`, all 3 tables, and seed data).

2. **Open the project**
   - Create a new ASP.NET MVC (.NET Framework) project in Visual Studio named `LibraryMS`.
   - Copy all folders (`Models`, `Controllers`, `ViewModels`, `Filters`, `Views`, `App_Start`) into your project, overwriting defaults.
   - Replace `Web.config` and `Global.asax.cs` with the ones provided.
   - Install NuGet package: `EntityFramework` (version 6.x).
   - Create an empty `Uploads` folder in the project root (for book cover images) — mark it as "Content" / include in project.

3. **Update connection string**
   - In `Web.config`, update the `LibraryDBEntities` connection string to match your SQL Server instance name.

4. **Run the project**
   - Press F5. You'll land on the Login page.
   - **Admin login:** admin@library.com / admin123
   - **Student login:** ali@student.com / student123

## Module → File Map

| Module | Files |
|---|---|
| Authentication / Session / Roles | `Controllers/AccountController.cs`, `Filters/SessionAuthorizeAttribute.cs`, `Views/Account/Login.cshtml` |
| Book Management (Admin CRUD) | `Controllers/BooksController.cs`, `Views/Books/*` |
| Borrowing Management (Student) | `Controllers/BorrowController.cs`, `Views/Borrow/Index.cshtml`, `Views/Borrow/History.cshtml` |
| File Upload (cover image) | `BooksController.Create/Edit` (saves to `/Uploads`, stores path in `Books.CoverImage`) |
| LINQ JOIN Query 1 (Student, Book, Date) | `BorrowController.Query1_StudentBookBorrowDate` |
| LINQ JOIN Query 2 (Book, Total Borrowed) | `BorrowController.Query2_BookBorrowCount` |
| LINQ JOIN Query 3 (Never Borrowed) | `BorrowController.Query3_StudentsNeverBorrowed` |
| Database Tables | `Database_Backup.sql` (Users, Books, BorrowRecords) |

## For Your Submission

- **Source Code** → this whole folder.
- **Database Backup** → `Database_Backup.sql` (script form; or right-click `LibraryDB` in SSMS → Tasks → Back Up... to generate a `.bak` file).
- **PDF of screenshots** → run the app, take screenshots of: Login, Admin Book list/Add/Edit, Student Browse/Borrow/History, and all 3 Query pages, then paste into Word and export as PDF.

## Notes
- Passwords are stored in plain text here for simplicity (assignment scope). For real use, hash passwords (e.g., BCrypt).
- `SessionAuthorizeAttribute` enforces role-based access — Admin-only actions are decorated with `[SessionAuthorize(Role = "Admin")]`.

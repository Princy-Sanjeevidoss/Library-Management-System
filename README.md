📚 Library Management System

A Console-based Library Management System developed in C# (.NET Framework) using Object-Oriented Programming (OOP) principles and a layered architecture. The application enables administrators and users to manage library operations such as book management, borrowing, returning, user management, waitlists, and email notifications.

🚀 Features
👤 Authentication
User Registration
User Login
Role-based Access (Admin/User)


📖 Book Management (Admin)
Add Book
Update Book
Delete Book
View All Books
Search Books by Title
Filter Books (Available/Borrowed)


📚 Borrowing System
Borrow Books
Return Books
Automatic Due Date (14 Days)
Borrow History
Book Availability Tracking


⏳ Waitlist Management
Join Waitlist when a book is unavailable
Automatically notify the next user when the book becomes available


📧 Email Notification
SMTP-based Email Notifications
Waitlist Confirmation Email
Book Availability Notification


👥 User Management (Admin)
View Users
Update Users
Delete Users


💾 Data Storage
XML Serialization
Automatic Data Loading
Automatic Data Saving
Persistent Local Storage


🏗 Project Structure
LibraryManagementSystem
│
├── Data
│   └── LibraryDatabase.cs
│
├── Interfaces
│   ├── IAuthenticationService.cs
│   ├── IBookService.cs
│   ├── IBorrowService.cs
│   ├── IUserService.cs
│   └── IEmailService.cs
│
├── Models
│   ├── User.cs
│   ├── Admin.cs
│   ├── Book.cs
│   ├── BorrowRecord.cs
│   └── Waitlist.cs
│
├── Services
│   ├── AuthenticationService.cs
│   ├── BookService.cs
│   ├── BorrowService.cs
│   ├── UserService.cs
│   └── EmailService.cs
│
├── Utilities
│   └── ConsoleHelper.cs
│
├── Program.cs
└── App.config


💻 Technologies Used
C#
.NET Framework
Object-Oriented Programming (OOP)
XML Serialization
SMTP (Email Notifications)
LINQ
Console Application


🧩 OOP Concepts Used
Encapsulation
Abstraction
Inheritance
Polymorphism (through Interfaces)


📌 Design Principles
Layered Architecture
Separation of Concerns
Interface-Based Programming
Single Responsibility Principle (SRP)
Reusable Utility Classes


📂 Data Storage
The application stores data locally using XML files:
books.xml
users.xml
borrowrecords.xml
waitlists.xml



🎯 Future Enhancements
Fine calculation for overdue books
Book reservation feature
Password encryption
Dashboard and reports
Database integration (SQL Server/MySQL)
Windows Forms or ASP.NET Core Web version
QR/Barcode-based book management


👩‍💻 Developed By
Princy sanjeevidoss

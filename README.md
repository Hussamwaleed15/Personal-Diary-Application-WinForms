# 📔 Personal Diary Application (WinForms + SQL Server)

## 📝 Project Description
A Windows Forms desktop application for managing a personal diary. Users can write, edit, delete, and search diary entries. The app uses **SQL Server** as the backend with **stored procedures** for all database operations.

## 🛠️ Technologies Used
- C# (.NET Framework / .NET Core)
- Windows Forms (WinForms)
- ADO.NET
- SQL Server
- Stored Procedures
- Visual Studio

## ✨ Key Features
- User authentication (login/register).
- Create, edit, delete diary entries.
- Search entries by title, date, or content.
- Secure database access using stored procedures.
- Clean and intuitive UI.

## 🚀 How to Run
1. Open `WindowsFormsApp1.sln` in Visual Studio.
2. Restore NuGet packages (if any).
3. Update the database connection string in `App.config` or `Settings`.
4. Run the SQL scripts in `Scripts/` to create tables and stored procedures on your SQL Server.
5. Build and run (F5).

## 📁 Project Structure
Personal-Diary-Application-WinForms/
├── WindowsFormsApp1/ # Main project (forms, code)
├── Scripts/ # SQL scripts (tables, stored procedures)
├── WindowsFormsApp1.sln
├── README.md
└── .gitignore

## 🔮 Future Improvements
- Add rich text formatting (RTF).
- Export entries to PDF.
- Cloud backup.

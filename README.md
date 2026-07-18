# 🎓 Student Management System

A Student Management System developed using **ASP.NET Core MVC (.NET 10)** and **MySQL** with **ADO.NET**. The application allows users to manage student records through Create, Read, Update, and Delete (CRUD) operations with a clean and responsive user interface.

---

## 📌 Features

- ➕ Add New Student
- 📋 View Student List
- ✏️ Edit Student Details
- 🗑️ Delete Student
- 🔍 Search Students
- ✅ Input Validation
- 📱 Responsive Bootstrap Interface
- 🗄️ MySQL Database Integration using ADO.NET

---

## 🛠️ Technologies Used

- ASP.NET Core MVC (.NET 10)
- C#
- MySQL
- ADO.NET (MySql.Data)
- Bootstrap 5
- HTML5
- CSS3
- JavaScript

---

## 📂 Project Structure

```
StudentManagementSystem
│
├── Controllers
│   ├── HomeController.cs
│   └── StudentController.cs
│
├── Data
│   └── DbHelper.cs
│
├── Models
│   └── Student.cs
│
├── Views
│   ├── Home
│   ├── Student
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   └── Shared
│
├── wwwroot
│   ├── css
│   ├── js
│   └── images
│
├── appsettings.json
├── Program.cs
└── WebApplication-MVC.csproj
```

---

## ⚙️ Requirements

- Visual Studio 2022
- .NET 10 SDK
- MySQL Server 8.0+
- MySQL Workbench
- MySql.Data NuGet Package

---

## 📦 Installation

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/StudentManagementSystem.git
cd StudentManagementSystem
```

### 2. Install the Required Package

```bash
dotnet add package MySql.Data
```

### 3. Create the Database

Run the following SQL in MySQL Workbench.

```sql
CREATE DATABASE studentdb;

USE studentdb;

CREATE TABLE Students
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Course VARCHAR(100),
    Age INT
);
```

### 4. Configure the Database Connection

Update the connection string inside **DbHelper.cs**.

```csharp
private readonly string connectionString =
"server=localhost;database=studentdb;user=root;password=YOUR_PASSWORD;";
```

Replace **YOUR_PASSWORD** with your MySQL password.

---

### 5. Run the Project

```bash
dotnet build
dotnet run
```

Open your browser.

```
http://localhost:5238
```

or

```
http://localhost:5238/Student
```

(Use the URL displayed in your terminal.)

---

## 📷 Screenshots

Example:

```markdown
![Student List](screenshots/students.png)
```

---

## 📋 Database Schema

### Students Table

| Column | Type |
|---------|------|
| Id | INT (Primary Key) |
| Name | VARCHAR(100) |
| Email | VARCHAR(100) |
| Course | VARCHAR(100) |
| Age | INT |

---

## 🚀 Future Improvements

- Login & Authentication
- Dashboard
- Course Management
- Pagination
- Export to PDF
- Student Photo Upload
- Attendance Management

---

## 👨‍💻 Author

**Madhushi Illesinghe**

Student Management System using ASP.NET Core MVC (.NET 10), MySQL, and ADO.NET.

---

## 📄 License

This project is developed for educational purposes.

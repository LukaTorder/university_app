UniversityManager

A WPF desktop application for managing students, courses, enrollments, and grades.
Demonstrates database interaction, LINQ filtering and basic CRUD operations.

#Technologies

-C# / WPF – Desktop UI

-SQL Server – Database

-LINQ – Filtering and search

-ADO.NET – Database access

#Features

-View all students and their enrollments

-Search students by email (supports partial match)

-Add new students 

-Assign courses to students

-Assign and update student grades

##Show all students by typing "SHOWALL" in the search box.

#Project Structure
-UniversityManager.sln
-README.md
-CreateDatabase.sql
-UniversityApp/
    ├─ MainWindow.xaml
    ├─ MainWindow.xaml.cs
    ├─ other project files (XAML, code-behind, etc.)
-Screenshots/
      ├── mainwindow.png
      


# =Main Window
![Main Window](Screenshots/mainwindow.png)

#Database

Database name: UniversityApp

Tables:

Students – StudentId, Name, Email

Courses – CourseId, Title, Credits

Enrollments – StudentId, CourseId, Grade

##Database Setup

Open SQL Server Management Studio or Visual Studio SQL editor.

Run the provided script: CreateDatabase.sql

Creates the database, tables, and inserts sample data.

Update the connection string in MainWindow.xaml.cs:

string connectionString = @"Server=YOUR_SERVER_NAME;Database=UniversityApp;Trusted_Connection=True;";


Replace YOUR_SERVER_NAME with your SQL Server instance (e.g., (localdb)\MSSQLLocalDB or .\SQLEXPRESS).

##How to Run

Open the solution UniversityManager.sln in Visual Studio

Build the solution

Run the project

##Adding Students & Courses

Example of adding a new student (via input box in app):

string name = Interaction.InputBox("Enter student name:", "Add Student", "");
string email = Interaction.InputBox("Enter student email:", "Add Student", "");


##Enroll a student in a course:

string insertQuery = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";

Searching Students with LINQ

Students are loaded into a class-level list:

var filtered = studentsList
    .Where(s => s.Email.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
    .ToList();


Allows partial matches

Decouples search from SQL queries



Notes

Emails in sample data are sanitized for privacy.

Demonstrates database CRUD, LINQ filtering, and WPF data binding.

Recruiters can easily run the app by following the setup instructions.

##OWNERS NOTE!!!

this is my first project and I understand lots of efficiency is lost, due to lack of experience,
this project is just my way to show that I can and always will work to create something,
many other projects are coming in the future with even more improvements.
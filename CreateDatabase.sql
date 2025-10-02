
CREATE DATABASE UniversityApp;
GO

USE UniversityApp;
GO

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL
);


CREATE TABLE Courses (
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Credits INT NOT NULL
);


CREATE TABLE Enrollments (
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    Grade NVARCHAR(5) NULL,
    PRIMARY KEY (StudentId, CourseId),
    FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE
);


INSERT INTO Courses (Title, Credits) VALUES
('Algebra', 3),
('Multimedia Design', 4),
('Informatics', 4),
('C++', 3),
('French', 2),
('Physics', 3),
('History', 2);

INSERT INTO Students (Name, Email) VALUES
('Luka Tomadze', 'luka@example.com'),
('Rezi Japaridze', 'rezi@example.com'),
('Ana Kiladze', 'ana@example.com'),
('Gigla Gamtsemlidze', 'gigla@example.com'),
('Sebe Pataridze', 'sebe@example.com');



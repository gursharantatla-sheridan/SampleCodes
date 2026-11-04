-- Create database
IF DB_ID('Employees') IS NULL
CREATE DATABASE Employees;
GO

USE Employees;
GO

-- Drop tables if they exist
DROP TABLE IF EXISTS Employees;
DROP TABLE IF EXISTS Departments;
GO


CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    HireDate DATE NOT NULL,
    DepartmentID INT FOREIGN KEY REFERENCES Departments(DepartmentID) ON DELETE CASCADE,
    ManagerID INT NOT NULL,
    IsManager BIT NOT NULL
);

INSERT INTO Departments (DepartmentName) 
VALUES 
('Human Resources'),
('IT'),
('Finance'),
('Marketing'),
('Operations');

INSERT INTO Employees (Name, Address, HireDate, DepartmentID, ManagerID, IsManager)
VALUES 
('Alice Johnson', 'Toronto, ON', '2022-01-10', 1, -1, 1),
('Charlie Brown', 'Brampton, ON', '2021-11-20', 2, 1, 0),
('Diana Ross', 'Hamilton, ON', '2022-05-25', 3, -1, 1),
('Eve Adams', 'Ottawa, ON', '2023-07-10', 4, 4, 0),
('Frank White', 'London, ON', '2020-09-12', 5, -1, 1),
('Grace Lee', 'Kingston, ON', '2023-02-28', 5, 6, 0);

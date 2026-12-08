create database CompanyDB;
go
use CompanyDB;
go

create table Departments(
	DepartmentID INT PRIMARY KEY IDENTITY(1,1),
	DepartmentName varchar(100) not null unique,
	Manager varchar(100)
);

CREATE TABLE Employees(
	EmployeeID INT PRIMARY KEY IDENTITY(1,1),
	EmployeeName VARCHAR(100) NOT NULL,
	Salary DECIMAL(10,2),
	DepartmentID INT NOT NULL,
	FOREIGN KEY (DepartmentID)
		REFERENCES Departments(DepartmentID)
);

Create table Skills(
	SkillID INT PRIMARY KEY IDENTITY(1,1),
	SkillName VARCHAR(100)NOT NULL UNIQUE
);

CREATE TABLE EmployeeSkills (
    EmployeeID INT,
    SkillID INT,

    PRIMARY KEY (EmployeeID, SkillID),

    FOREIGN KEY (EmployeeID)
        REFERENCES Employees(EmployeeID),

    FOREIGN KEY (SkillID)
        REFERENCES Skills(SkillID)
);

INSERT INTO Departments (DepartmentName, Manager)
VALUES
('IT', 'Suresh'),
('HR', 'Ramesh'),
('Finance', 'Rajesh'),
('Sales', 'Mahesh');

INSERT INTO Employees
(EmployeeName, Salary, DepartmentID)
VALUES
('Rahul', 65000, 1),
('Priya', 45000, 2),
('Arjun', 85000, 1),
('Sneha', 55000, 3),
('Neha', 75000, 1),
('Vikram', 40000, 4),
('Amit', 60000, 3),
('Sara', 48000, 2);

INSERT INTO Skills (SkillName)
VALUES
('C#'),
('SQL'),
('Java'),
('Python'),
('Excel'),
('Accounting'),
('Recruitment');

INSERT INTO EmployeeSkills
(EmployeeID, SkillID)
VALUES
(1, 1),
(1, 2),
(2, 5),
(2, 7),
(3, 3),
(3, 2),
(4, 5),
(4, 6),
(5, 4),
(5, 2);

select * from Departments;
select * from Employees;
select * from Skills;
select * from EmployeeSkills;

--TASK
create database ShoppingDB;
go
use ShoppingDB;
go

create table Customers(
	CustomerID INT PRIMARY KEY IDENTITY(1,1),
	CustomerName VARCHAR(100) NOT NULL,
	Email VARCHAR(100) UNIQUE,
	City VARCHAR(100) 
);

create table Orders(
	OrderID INT PRIMARY KEY IDENTITY(101,1),
	CustomerID INT,
	OrderDate DATE,
	Amount INT,
	FOREIGN KEY (CustomerID)
		REFERENCES Customers(CustomerID)
);

INSERT INTO Customers(CustomerName, Email, City)
VALUES
('Kiran', 'kiran@example.com', 'Hyderabad'),
('Meera', 'meera@example.com', 'Mumbai'),
('David', 'david@example.com', 'Bangalore'),
('Farhan', 'farhan@example.com', 'Delhi'),
('Kavya', 'kavya@example.com', 'Chennai');

INSERT INTO Orders(CustomerID, OrderDate, Amount)
VALUES
(1, '2026-12-01', 15000),
(2, '2026-12-02', 8500),
(1, '2026-12-03', 22000),
(3, '2026-12-04', 4500),
(4, '2026-12-05', 12000),
(2, '2026-12-06', 7500);


select * from Customers;
select * from Orders;

UPDATE Customers
SET City='Hyderabad'
WHERE CustomerID=2;
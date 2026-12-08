CREATE DATABASE JOINSDB;
go
USE JOINSDB;
GO

CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);

INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');

SELECT e.EmployeeName,d.DepartmentName from Employees e INNER JOIN Departments d on e.DepartmentID=d.DepartmentID;
SELECT e.EmployeeName,d.DepartmentName from Employees e LEFT JOIN Departments d on e.DepartmentID=d.DepartmentID;
SELECT e.EmployeeName,d.DepartmentName from Employees e RIGHT JOIN Departments d on e.DepartmentID=d.DepartmentID;
SELECT e.EmployeeName,d.DepartmentName from Employees e FULL OUTER JOIN Departments d on e.DepartmentID=d.DepartmentID;

WITH HightSalaryEmployee AS (
SELECT EmployeeName,EmployeeID,Salary from Employees 
where Salary>60000
)
select * from HightSalaryEmployee;

WITH EmployeeDetails AS(
    SELECT e.EmployeeName,e.Salary,d.DepartmentName
    FROM Employees e
    inner join Departments d
    on e.DepartmentID=d.DepartmentID
)
Select * from EmployeeDetails 
where DepartmentName='IT';

--STORED PROCEDURES
CREATE PROCEDURE GetAllEmployees
AS
BEGIN
    SELECT * FROM Employees;
END;
GO

EXEC GetAllEmployees;

--PRCOEDURE FOR GetEmployeesByDepartment
CREATE PROCEDURE GetEmployeesByDepartment
    @DepartmentID INT
AS
BEGIN 
    SELECT * 
    FROM EMPLOYEES
    WHERE DepartmentID=@DepartmentID;
END;
GO

EXEC GetEmployeesByDepartment 101;
EXEC GetEmployeesByDepartment 102;
EXEC GetEmployeesByDepartment 103;

--PROCEDURE FOR GetEmployeesBySalary
CREATE PROCEDURE GetEmployeesBySalary
    @MinSalary Decimal(10,2),
    @MaxSalary Decimal(10,2)
AS
BEGIN
    SELECT EmployeeName,Salary
    FROM Employees
    WHERE Salary BETWEEN @MinSalary AND @MaxSalary;
END;
GO

EXEC GetEmployeesBySalary 45000,75000;

--PROCEDURE FOR GetHighSalaryEmployees
CREATE PROCEDURE GetHighSalaryEmployees
    @MinSalary Decimal(10,2) = 50000
AS
BEGIN
    SELECT *
    FROM Employees
    WHERE Salary>@MinSalary;
END;
GO

EXEC GetHighSalaryEmployees;
EXEC GetHighSalaryEmployees 70000;


CREATE PROCEDURE FindEmployee
    @EmployeeID INT
AS 
BEGIN
    IF EXISTS(
        select 1
        from Employees
        where EmployeeID=@EmployeeID
    )
    BEGIN
        SELECT * 
        FROM Employees
        where EmployeeID=@EmployeeID
    END
    ELSE
    BEGIN
        PRINT 'Employee not found'
    END
END;
GO

EXEC FindEmployee 1;
EXEC FindEmployee 999;
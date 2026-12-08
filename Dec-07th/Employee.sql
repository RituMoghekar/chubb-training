CREATE DATABASE EmployeeDB;
Go
USE EmployeeDB;
Go

CREATE TABLE Employees(
	EmployeeID INT PRIMARY KEY IDENTITY(1,1),
	EmployeeName VARCHAR(100) NOT NULL,
	Department VARCHAR(50),
	Salary DECIMAL(10,2),
	City VARCHAR(50),
	JoiningDate DATE
);

Insert into Employees
(EmployeeName, Department, Salary, City, JoiningDate)
values
('Rahul Sharma', 'IT', 65000, 'Hyderabad', '2024-01-15');

INSERT INTO Employees
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');

select * from Employees;
select EmployeeName,Department from Employees;

select * from Employees
where Department='IT';

select * from Employees
where Salary>60000;

select * from Employees
where Department='IT'
and City='Hyderabad';

update Employees
set Salary=70000
where EmployeeID=1;

update Employees
set Salary=50000,
	City='Hyderabad'
where EmployeeID=2;

update Employees
set Salary=Salary*1.10
where Department='IT';

delete from Employees
where EmployeeID=5;

delete from Employees
where City='Delhi';

--TASK
select * from Employees
where Department='Finanace';

select * from Employees
where Salary>50000;

select * from Employees
where Department='IT'
and City='Bangalore';
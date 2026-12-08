CREATE DATABASE companyDB;
Go
USE companyDB;
go
create table Departments(
departmentID INT PRIMARY KEY IDENTITY(1,1),
departmentName varchar(100) NOT NULL UNIQUE,
manager varchar(100)
);
CREATE TABLE Employees(
EmployeeID INT PRIMARY KEY IDENTITY(1,1),
EmployeeName varchar(100) NOT NULL,
Salary Decimal(10,2),
departmentID INT NOT NULL,
FOREIGN KEY(departmentID)
REFERENCES Departments(departmentID)
);
CREATE TABLE Skills (
    SkillID INT PRIMARY KEY IDENTITY(1,1),
    SkillName VARCHAR(100) NOT NULL UNIQUE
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
select * from Departments
select * from Employees
select * from Skills
select * from EmployeeSkills
create database ShoppingDB;
go
USE ShoppingDB;
go
create table Customers(
CustomerID INT PRIMARY KEY IDENTITY(1,1),
CustomerName VARCHAR(100) NOT NULL,
Email VARCHAR(100) UNIQUE,
City VARCHAR(100)
);
CREATE TABLE Orders(
OrderID int PRIMARY KEY IDENTITY(1,1),
OrderDate date,
Amount decimal(10,2),
CustomerID INT NOT NULL,
FOREIGN KEY(CustomerID)
 References Customers(CustomerID));
INSERT INTO Customers(CustomerName,Email,City) 
VALUES
('kiran','kiran@gamil.com','hyderabad'),
('meera','meera@gmail.com','mumbai'),
('david','david@gmail.com','banglore'),
('farhan','farhan@gmail.com','delhi'),
('kavya','kavya@gmail.com','chennai');
INSERT INTO Orders(CustomerID,OrderDate,Amount) 
VALUES
(1 ,'2026-12-01', 15000),
(2 ,'2026-12-02', 8500),
(1 ,'2026-12-03 ',22000),
(3 ,'2026-12-04', 4500),
(4 ,'2026-12-05' ,12000),
(2 ,'2026-12-06' ,7500);
SELECT * FROM Customers;
SELECT * FROM Orders;
update Customers set City='hyderabad' where CustomerID=2;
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
SELECT EmployeeName,EmployeeID,Salary 
from Employees 
where Salary>60000
)
select * from HightSalaryEmployee;
WITH EmployeeDetails AS(
select e.EmployeeName,e.Salary,d.DepartmentName from Employees e inner join Departments d on
e.DepartmentID=d.DepartmentID)
Select * from EmployeeDetails where DepartmentName='IT';
create procedure GetAllEmployees 
AS
BEGIN
SELECT * from Employees
END;
GO
EXEC GetAllEmployees
create procedure GetEmployeeByDepartment
@DepartmentId int
AS
BEGIN 
select * from Employees 
where 
DepartmentID=@DepartmentId
END;
Go
EXEC GetEmployeeByDepartment 101;
EXEC GetEmployeeByDepartment 102;
EXEC GetEmployeeByDepartment 103;
create procedure GetEmployeeBySalary
@MinSalary Decimal(10,2),
@MaxSalary Decimal(10,2)
AS
BEGIN
SELECT
EmployeeName,Salary
from
Employees
where Salary between @MinSalary and @MaxSalary
End;
go
exec getEmployeeBySalary 45000,75000;
create procedure GetHighSalaryEmployee
@MinSalary Decimal(10,2)=50000
AS
BEGIN
Select  * from Employees where Salary>@MinSalary
end;
go
exec GetHighSalaryEmployee 
exec GetHighSalaryEmployee 70000
create procedure FindEmployee
@EmployeeId int
AS
BEGIN
IF EXISTS(
Select 1 
from Employees 
where EmployeeID=@EmployeeId)
BEGIN
Select * from Employees where EmployeeID=@EmployeeId
End
else
begin
print 'Employee Not found'
end
end;
go
EXEC FindEmployee 1;
EXEC FindEmployee 999;
CREATE DATABASE BankingDB;
go
Use BankingDB;
go
create table Accounts(
AccountID INT primary key,
AccountHolder varchar(100),
Balance Decimal(10,2)
);
INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;
begin transaction
update Accounts
set Balance=Balance-10000
where AccountID=101
update Accounts
set Balance=Balance+10000
where AccountID=102
 commit transaction
 select * from Accounts
CREATE DATABASE EmployeeDB;
Go
USE EmployeeDB;
Go
CREATE TABLE EMPLOYEE(
EmployeeID INT PRIMARY KEY IDENTITY(1,1),
EmployeeName VARCHAR(100) NOT NULL,
Department VARCHAR(50),
Salary Decimal(10,2),
City VARCHAR(100),
JoiningDate DATE
);
INSERT INTO EMPLOYEE(EmployeeName,Department,Salary,City,JoiningDate)
VALUES
('Rahul','IT',65000,'Hyderabad','2026-12-07');
INSERT INTO Employee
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
select * from EMPLOYEE;
select EmployeeName,Department from EMPLOYEE;
update EMPLOYEE set salary=70000 WHERE EmployeeID=1;
select * from EMPLOYEE;
UPDATE EMPLOYEE SET Salary=50000,CITY='Hyderabad' where EmployeeID=2;
update EMPLOYEE set Salary=salary*1.10 where Department='IT';
delete EMPLOYEE where city='Delhi';

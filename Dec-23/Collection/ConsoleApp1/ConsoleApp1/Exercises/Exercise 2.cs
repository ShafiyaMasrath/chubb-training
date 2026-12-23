using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exercises
{
    internal class Exercise_2
    {
        Dictionary<string, List<Employee>> departments =
                    new Dictionary<string, List<Employee>>()
                {
            {
                "IT", new List<Employee>()
                {
                    new Employee { Id = 1, Name = "Rahul", Designation = "Developer" },
                    new Employee { Id = 2, Name = "Priya", Designation = "Tester" },
                    new Employee { Id = 3, Name = "Arjun", Designation = "Team Lead" }
                }
            },

            {
                "HR", new List<Employee>()
                {
                    new Employee { Id = 4, Name = "Sneha", Designation = "HR Manager" },
                    new Employee { Id = 5, Name = "Kiran", Designation = "HR Executive" }
                }
            },

            {
                "Operations", new List<Employee>()
                {
                    new Employee { Id = 6, Name = "Amit", Designation = "Coordinator" },
                    new Employee { Id = 7, Name = "Neha", Designation = "Operations Manager" }
                }
            }
                };
        public void AddDepartment(string departmentName)
        {
            if (!departments.ContainsKey(departmentName))
            {
                departments.Add(departmentName, new List<Employee>());
                Console.WriteLine("Department added successfully");
            }
            else
            {
                Console.WriteLine("Department already exists");
            }
        }

        // 2. Add employee to an existing department
        public void AddEmployee(string departmentName, Employee emp)
        {
            if (departments.ContainsKey(departmentName))
            {
                departments[departmentName].Add(emp);
                Console.WriteLine("Employee added successfully");
            }
            else
            {
                Console.WriteLine("Department not found");
            }
        }

        // 3. Search employee across all departments by ID
        public void SearchEmployee(int id)
        {
            foreach (var dept in departments)
            {
                foreach (Employee emp in dept.Value)
                {
                    if (emp.Id == id)
                    {
                        Console.WriteLine("Employee Found");
                        Console.WriteLine("Department: " + dept.Key);
                        Console.WriteLine("Name: " + emp.Name);
                        Console.WriteLine("Designation: " + emp.Designation);
                        return;
                    }
                }
            }

            Console.WriteLine("Employee not found");
        }

        // 4. Transfer employee from IT to HR
        public void TransferEmployee(int id)
        {
            Employee emp = departments["IT"].Find(e => e.Id == id);

            if (emp != null)
            {
                departments["IT"].Remove(emp);
                departments["HR"].Add(emp);

                Console.WriteLine("Employee transferred from IT to HR");
            }
            else
            {
                Console.WriteLine("Employee not found in IT");
            }
        }

        // 5. Display employee count of each department
        public void DisplayEmployeeCount()
        {
            foreach (var dept in departments)
            {
                Console.WriteLine(dept.Key + ": " + dept.Value.Count);
            }
        }

        // 6. Identify department with highest employee count
        public void HighestEmployeeDepartment()
        {
            string highestDepartment = "";
            int highestCount = 0;

            foreach (var dept in departments)
            {
                if (dept.Value.Count > highestCount)
                {
                    highestCount = dept.Value.Count;
                    highestDepartment = dept.Key;
                }
            }

            Console.WriteLine("Department: " + highestDepartment);
            Console.WriteLine("Employee Count: " + highestCount);
        }

        // 7. Display total number of employees
        public void TotalEmployees()
        {
            int total = 0;

            foreach (var dept in departments)
            {
                total = total + dept.Value.Count;
            }

            Console.WriteLine("Total Employees: " + total);
        }
    }
}

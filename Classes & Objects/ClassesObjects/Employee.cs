using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.ClassesObjects
{
    internal class Employee
    {
        private int EmployeeId;
        private string EmployeeName;
        private string EmployeeDesignation;

        private int EmployeeSalary;

        public Employee(int employeeId, string employeeName, string employeeDesignation, int employeeSalary)
        {
            EmployeeId = employeeId;
            EmployeeName = employeeName;
            EmployeeDesignation = employeeDesignation;
            EmployeeSalary = employeeSalary;
        }

        public void displayDetails()
        {
            Console.WriteLine($"Emplyee Id : {EmployeeId}");
            Console.WriteLine($"Emplyee Name :{EmployeeName}");
            Console.WriteLine($"Emplyee Designation : {EmployeeDesignation}");
            Console.WriteLine($"Emplyee Salary : {EmployeeSalary}");

        }

        public int CalculateAnnualSalary()
        {
            return EmployeeSalary * 12;
        }
    }
}

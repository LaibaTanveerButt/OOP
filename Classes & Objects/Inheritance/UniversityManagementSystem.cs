using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Inheritance
{
    internal class UniversityManagementSystem
    {

    }

    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email {  get; set; }

        public Person(string name, int age, string email)
        {
            Name = name;
            Age = age;
            Email = email;
            Console.WriteLine("parent contstructor executes!!!");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Name is: {Name},Age is:{Age},Email is: {Email}");
        }
    }

    public class Student: Person
    {
        public string RollNumber { get; set; }
        public string Department {  get; set; }

        public Student(string name,int age,string email,string rollno, string department) : base(name, age, email)
        {
            RollNumber = rollno;
            Department = department;
            Console.WriteLine("student contstructor executes!!!");
        }

        public void AttendClass()
        {
            Console.WriteLine($"Student with roll number {RollNumber} attend the class having department {Department}");
        }
    }

    public class Teacher:Person
    {
        public string EmployeeId {  get; set; }
        public string Subject {  get; set; }

        public Teacher(string name,int age,string email,string employeeId, string subject):base(name,age,email)
        {
            EmployeeId = employeeId;
            Subject = subject;
            Console.WriteLine("teacher contstructor executes!!!");
        }

        public void Teach()
        {
            Console.WriteLine($"Teacher with Id {EmployeeId} teaches subject {Subject}");
        }

    }
}

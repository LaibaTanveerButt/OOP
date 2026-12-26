using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Composition
{
    public class Laptop
    {
        public string Brand {  get; set; }

        public int Processor {  get; set; }

        public string Name { get; set; }

        public Laptop(string brand,int processor,string name)
        {
            Brand = brand;
            Processor = processor;
            Name = name;
        }
    }

    public class Student
    {
        public Laptop myLaptop;

        public string Name { get; set; }

        public Student(string brand,int proc,string laptopName,string name)
        {
            myLaptop = new Laptop(brand, proc, laptopName);
            Name= name;
        }

        public void Details()
        {
            Console.WriteLine($"Student {Name} has Laptop {myLaptop.Name},with processors {myLaptop.Processor} and brand is {myLaptop.Brand}");
        }

    }
}

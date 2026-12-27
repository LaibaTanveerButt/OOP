using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Aggregation
{
    public class Professors
    {
        public string Name { get; set; }

        public string ID {  get; set; }
        public string Subject {  get; set; }

        public Professors(string name,string id,string subject)
        {
            Name = name;
            ID = id;
            Subject = subject;
        }
        public void displayProf()
        {
            Console.WriteLine($"Prof name: {Name}, id: {ID}, Subject {Subject}");
        }
    }
    public class Department
    {
        public string DeptName { get; set; }

        public List<Professors> prof;

        public Department(string deptName, List<Professors> professors)
        {

            prof = professors;
            DeptName = deptName;
        }

        public void Details()
        {
            Console.WriteLine($"Dept {DeptName}");
            foreach (Professors prof in prof)
            {
                prof.displayProf();
            }

        }
    }
}

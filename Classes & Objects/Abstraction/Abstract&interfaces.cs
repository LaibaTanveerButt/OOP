using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Abstraction
{
    internal class Abstract_interfaces
    {
    }

    public abstract class Employee{

        public abstract void isEmployee();

    }

    public interface IPayable
    {
        public void isPay();
    }

    public interface IReportable
    {
        public void isReport();

    }


    public class Developer : Employee,IPayable,IReportable
    {
        public override void isEmployee()
        {
            Console.WriteLine("Developer is an employeer!!!");
        }

        public void isPay()
        {
            Console.WriteLine("Developer is payable!!!");
        }

        public void isReport()
        {
            Console.WriteLine("Developer is reportable!!!");
        }
    }
}

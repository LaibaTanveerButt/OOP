using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Polymorphism
{
    internal class CompileTimePolymorphism  //method overloading and operator overloading
    {
    }

    public class Calculator
    {
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public int Multiply(int a, int b, int c)
        {
            return a * b * c;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }
    }
}

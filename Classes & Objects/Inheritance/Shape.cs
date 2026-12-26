using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Inheritance
{
    public class Shape
    {
        public double Side {  get; set; }

        public Shape(double side)
        {
            Side = side;
        }
        public virtual void CalculateArea()
        {
            Console.WriteLine("Base class function!!");
        }
    }

    public class Circle : Shape
    {

        public Circle(int radius):base(radius)
        {

        }
        public override void CalculateArea()
        {
            Console.WriteLine($"Area of circle is: {3.14 * Side * Side}");
        }
    }

    public class Square : Shape
    {

        public Square(int side) : base(side)
        {

        }
        public override void CalculateArea()
        {
            Console.WriteLine($"Area of square is: {Side * Side}");
        }
    }

    public class Rectangle : Shape
    {
        private double Height;

        public Rectangle(double width,double height) : base(width)
        {
            Height = height;
        }
        public override void CalculateArea()
        {
            Console.WriteLine($"Area of Rectangle is: {Side * Height}");
        }
    }
}

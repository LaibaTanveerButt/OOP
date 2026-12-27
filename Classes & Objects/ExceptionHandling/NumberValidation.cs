using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.ExceptionHandling
{
    public class Calculator
    {
        public int NumberDivision(int a, int b)
        {
            int result = 0;
            try
            {
                result = a / b;
            }
            catch(Exception ex) 
            {
            
                Console.WriteLine(ex.Message);
            }
               return result; 
        }
    } 
}

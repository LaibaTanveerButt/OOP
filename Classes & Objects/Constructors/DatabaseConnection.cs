using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Classes___Objects.Constructors
{
    internal class DatabaseConnection
    {
        private static string connectionString;

        static DatabaseConnection()
        {
            connectionString = "ABCD";
            Console.WriteLine("static constructor executed!!!");
        }

        public DatabaseConnection()
        {
            Console.WriteLine("Connection string has been updated!!!");
        }
    }
}

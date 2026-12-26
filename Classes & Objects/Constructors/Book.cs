using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Classes___Objects.Constructors
{
    internal class Book
    {
        private string name;
        private int id;
        private string author;


        public Book(string name, int id, string author)
        {
            this.name = name;
            this.id = id;
            this.author = author;
        }

        //Copy Constructor
        public Book(Book book)
        {
           id= book.id;
           name= "And the mountains echoed";
           author= book.author;
        }

        public void display()
        {
            Console.WriteLine($"Book id: {id},Book name: {name},Author name: {author}");
        }
    }
}

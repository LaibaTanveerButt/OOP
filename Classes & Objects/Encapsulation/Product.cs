using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Encapsulation
{
    internal class Product
    {
        private int price;
        private string name;
        private int stockQuantity;

        public Product(int price, string name, int stockQuantity)
        {
            Price = price;
            this.name = name;
            StockQuantity = stockQuantity;
           
        }

        public int Price
        {
            get
            {
                return price;
            }

            set
            {
                if (value >= 0)
                {
                    price = value;
                }
            }
        }

        public int StockQuantity
        {
            get
            {
                return stockQuantity;
            }
            set
            {
                if(value >= 0)
                {
                    stockQuantity = value;
                }

            }
        }

        public void increaseStock(int quantity)
        {
            if (quantity >= 0)
            {
                StockQuantity += quantity;
            }     
        }

        public void sellProduct(int quantity)
        {
            if (quantity >= 0 && quantity <= StockQuantity)
            {
                StockQuantity -= quantity;
                Console.WriteLine($"Product sold:{Price},{name},{StockQuantity}");
                
            }
            else
            {
                Console.WriteLine("Invalid quantity");
            }
        }
    }
}
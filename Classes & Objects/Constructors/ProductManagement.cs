using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Constructors
{
    internal class ProductManagement
    {
        private int productId;
        private string productName;

        private int quantity;
        private int price;

        public ProductManagement()
        {
            Console.WriteLine($"Product created :{productId},{productName},{quantity},{price}");
        }

        public ProductManagement(int productId, string productName, int quantity, int price)
        {
            this.productId = productId;
            this.productName = productName;
            this.quantity = quantity;
            this.price = price;
        }

        public ProductManagement(string productName, int price)
        {
            this.productName = productName;
            this.price = price;
        }

        public void displayProductDetails()
        {
            Console.WriteLine($"Product id: {productId},product name: {productName},quantity: {quantity},price: {price}");
        }
    }
}

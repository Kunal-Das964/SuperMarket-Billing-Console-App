using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Super_Market_Billing_System
{
    public class Program
    {
        public static Product[] products = new Product[100];
        public static Customer[] customers = new Customer[50];
        public static CartItem[] cart = new CartItem[50];

        public static int productCount = 0, customerCount = 0, cartCount = 0;

        static void Main(string[] args)
        {
            // Objects
            Admin_Page adminPage = new Admin_Page();
            User_Page userPage = new User_Page();

            // Main Menu
            Console.WriteLine("-----Welcome to Super Market Billing System-----");
            while (true)
            {
                Console.WriteLine("\n1. Admin Login\n2. User Menu\n3. Exit");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: adminPage.AdminMenu(); break;
                    case 2: userPage.UserMenu(); break;
                    case 3: return;
                }
            }
        }
    }

    // Product Class
    public class Product
    {
        public int ProductCode { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } // Avilable stock
    }

    // Customer Class
    public class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
    }

    // CartItem Class
    public class CartItem
    {
        public int ProductCode { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Amount => Price * Quantity;
    }
}

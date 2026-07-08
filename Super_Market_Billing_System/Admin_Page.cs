using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Super_Market_Billing_System
{

    /* need to update these all int.Parse
    AdminMenu()
    AddProduct() → code, quantity
    UpdateProduct() → code, choice, quantity
    DeleteProduct()
    ProductQueries()
    SearchByPrice() → min, max*/
    public class Admin_Page
    {
        
        public void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("\n----------Admin----------");
                Console.WriteLine("1. Add Product\n2. View Product\n3. Update Product\n4. Delete Product\n5. Product Queries\n6. Exit");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("❌ Invalid input");
                    continue;
                }


                switch (choice)
                {
                    case 1: AddProduct(); break;
                    case 2: ViewProduct(); break;
                    case 3: UpdateProduct(); break;
                    case 4: DeleteProduct(); break;
                    case 5: ProductQueries(); break;
                    case 6: return;
                    default: Console.WriteLine("Enter the Correct option number."); break;
                }
            }
        }

        // For adding Product
        public void AddProduct()
        {
            if (Program.productCount >= Program.products.Length)
            {
                Console.WriteLine("Array Full");
                return;
            }

            Console.Write("Product Code: ");
            int code;
            if (!int.TryParse(Console.ReadLine(), out code))
            {
                Console.WriteLine("❌ Invalid input");
                return;
            }

            for (int i = 0; i < Program.productCount; i++)
            {
                if (Program.products[i].ProductCode == code)
                {
                    Console.WriteLine("Duplicate Product Code");
                    return;
                }
            }

            Console.Write("Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Product Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Product Quantity: ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("❌ Invalid input");
                return;
            }


            if (price <= 0 || quantity < 0)
            {
                Console.WriteLine("Invalid price or quantity");
                return;
            } else
            {
                Program.products[Program.productCount] = new Product
                {
                    ProductCode = code,
                    Name = name,
                    Price = price,
                    Quantity = quantity
                };
                Program.productCount++;
                Console.WriteLine("Product added successfully.");
            }


            
        }

        // For View Products
        public void ViewProduct()
        {
            bool hasProduct = false;
            Console.WriteLine("\nProductCode | Name | Price | Quantity");
            Console.WriteLine("-------------------------------------");
            foreach (Product k in Program.products)
            {
                if (k != null)
                {
                    hasProduct = true;
                    Console.WriteLine($"{k.ProductCode} | {k.Name} | {k.Price} | {k.Quantity}");
                }

            }

            if(!hasProduct)
                Console.WriteLine("No product is found");
        }

        // For Update Product
        public void UpdateProduct()
        {
            bool isFound = false;
            Console.WriteLine("Enter the product code of the product which is going to be updated.");
            int code = int.Parse(Console.ReadLine());

            for (int i = 0; i < Program.productCount; i++)
            {
                if (Program.products[i].ProductCode == code)
                {
                    isFound = true;
                    Console.WriteLine("Which one do you want to update from these?");
                    while(true)
                    {
                        Console.WriteLine("\n1.Name\n2.Price\n3.Quantity\n4.Exit");
                        int choice = int.Parse(Console.ReadLine());

                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("Enter the new name of the Product.");
                                Program.products[i].Name = Console.ReadLine();
                                Console.WriteLine("Name Updated Successfully");
                                return;
                            case 2:
                                Console.WriteLine("Enter the new price of the Product.");
                                Program.products[i].Price = decimal.Parse(Console.ReadLine());
                                Console.WriteLine("Price Updated Successfully");
                                return;
                            case 3:
                                Console.WriteLine("Enter the new quantity of the Product.");
                                Program.products[i].Quantity = int.Parse(Console.ReadLine());
                                Console.WriteLine("Quantity Updated Successfully");
                                return;
                            case 4: return;
                            default:
                                Console.WriteLine("Invalid option");
                                break;

                        }
                    }
                    
                }
            }

            if (!isFound)
                Console.WriteLine("Product not found");

        }

        // For Delete Product
        public void DeleteProduct()
        {
            bool isFound = false;
            Console.WriteLine("Enter the Product Code");
            int code = int.Parse(Console.ReadLine());

            for (int i = 0; i < Program.productCount; i++)
            {
                if (Program.products[i].ProductCode == code)
                {
                    for (int j = i; j < Program.productCount - 1; j++)
                        Program.products[j] = Program.products[j + 1];

                    Program.productCount--;
                    Program.products[Program.productCount] = null;
                    isFound = true;
                    Console.WriteLine("✅ Product deleted successfully.");
                    return;
                }
            }

            if (!isFound)
                Console.WriteLine("Product not Found.");
        }

        // For Searching Product
        public void ProductQueries()
        {
            while (true)
            {
                Console.WriteLine("\n1. Search Product By Name\n2. Search Product By Price range\n3. Show low stock products (Quantity <= 5)\n4. Exit");
                int choice = int.Parse(Console.ReadLine());

                switch(choice)
                {
                    case 1: SearchByName(); break;
                    case 2: SearchByPrice(); break;
                    case 3: LowStock(); break;
                    case 4: return;
                }
            }
        }

        // Search Product By Name
        public void SearchByName()
        {
            bool isExist = false;
            Console.WriteLine("Enter the name to search.");
            string name = Console.ReadLine();

            for(int i = 0; i < Program.productCount; i++)
                if (Program.products[i].Name.ToLower().Contains(name.ToLower()))
                {
                    Console.WriteLine($"{Program.products[i].ProductCode} | {Program.products[i].Name} | {Program.products[i].Price} | {Program.products[i].Quantity}");
                    isExist = true;   
                }
            if (!isExist)
                Console.WriteLine("No such product is found");
        }

        // Search Product By Price
        public void SearchByPrice()
        {
            bool isExist = false;
            Console.Write("Enter the Minimum Price: ");
            decimal min = decimal.Parse(Console.ReadLine());

            Console.Write("Enter the Maximum Price: ");
            decimal max = decimal.Parse(Console.ReadLine());

            for (int i = 0; i < Program.productCount; i++)
                if (Program.products[i].Price >= min && Program.products[i].Price <= max)
                {
                    Console.WriteLine($"{Program.products[i].ProductCode} | {Program.products[i].Name} | {Program.products[i].Price} | {Program.products[i].Quantity}");
                    isExist = true;
                }
            if (!isExist)
            {
                Console.WriteLine("No Such Product Found");
            }
        }

        // Low Stock Product list (Q < 5) 
        public void LowStock()
        {
            Console.WriteLine("Product | Quantity");
            Console.WriteLine("------------------");
            bool isExist = false;
            for (int i= 0; i < Program.productCount; i++)
                if (Program.products[i].Quantity <= 5)
                {
                    Console.WriteLine($"{Program.products[i].Name} | {Program.products[i].Quantity}");
                    isExist = true;
                }
            if (!isExist)
            {
                Console.WriteLine("No Such Product Found");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Super_Market_Billing_System
{
    public class User_Page
    {
        public void UserMenu()
        {
            while (true)
            {
                Console.WriteLine("\n----------User----------");
                Console.WriteLine("1. Add Customer\n2. View Customers\n3. Update Customer\n4. Delete Customer\n5. Add to Cart\n6. Remove from Cart\n7. View Cart\n8. Generate Bill\n9. Back");

                int choice;

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number");
                    continue;   // menu phir se show hoga
                }


                switch (choice)
                {
                    case 1: AddCustomers(); break;
                    case 2: ViewCustomers(); break;
                    case 3: UpdateCustomers(); break;
                    case 4: DeleteCustomers(); break;
                    case 5: AddToCart(); break;
                    case 6: RemoveFromCart(); break;
                    case 7: ViewCart(); break;
                    case 8: GenerateBill(); break;
                    case 9: return;
                    default: Console.WriteLine("Invalid Input"); break;
                }
            }
        }

        // For adding Customers
        public void AddCustomers()
        {
            if (Program.customerCount >= Program.customers.Length)
            {
                Console.WriteLine("Array Full");
                return;
            }

            Console.Write("Customer Code: ");
            int customerID;

            if (!int.TryParse(Console.ReadLine(), out customerID))
            {
                Console.WriteLine("❌ Invalid Customer Code");
                return;
            }


            for (int i = 0; i < Program.customerCount; i++)
            {
                if (Program.customers[i].CustomerID == customerID)
                {
                    Console.WriteLine("Duplicate Customer ID");
                    return;
                }
            }

            Console.WriteLine("Enter the Customer Name: ");
            Program.customers[Program.customerCount] = new Customer
            {
                CustomerID = customerID,
                Name = Console.ReadLine()
            };
            Program.customerCount++;
        }

        // For View Customer
        public void ViewCustomers()
        {
            bool hasCustomer = false;
            Console.WriteLine("\nCustomers Code | Customers Name");
            Console.WriteLine("---------------------------------");
            foreach (Customer k in Program.customers)
            {
                if (k != null)
                {
                    hasCustomer = true;
                    Console.WriteLine($"{k.CustomerID} | {k.Name}");
                }

            }

            if (!hasCustomer)
                Console.WriteLine("No Customer is found");
        }

        // For Update Customer
        public void UpdateCustomers()
        {
            bool isFound = false;
            Console.WriteLine("Enter the Customer code of the customers which is going to be updated.");
            int customerID;

            if (!int.TryParse(Console.ReadLine(), out customerID))
            {
                Console.WriteLine("❌ Invalid Customer Code");
                return;
            }


            for (int i = 0; i < Program.customerCount; i++)
            {
                if (Program.customers[i].CustomerID == customerID)
                {
                    Console.WriteLine("Enter the new name of the Customer.");
                    Program.customers[i].Name = Console.ReadLine();
                    Console.WriteLine("Name Updated Successfully");
                    isFound = true;
                    break;
                }
            }

            if(!isFound)
                Console.WriteLine("Customer Not Found");
        }

        // For Delete Customer
        public void DeleteCustomers()
        {
            bool isFound = false;
            Console.WriteLine("Enter the Customer Code: ");
            int customerID;

            if (!int.TryParse(Console.ReadLine(), out customerID))
            {
                Console.WriteLine("❌ Invalid Customer Code");
                return;
            }


            for (int i = 0; i < Program.customerCount; i++)
            {
                if (Program.customers[i].CustomerID == customerID)
                {
                    for (int j = i; j < Program.customerCount - 1; j++)
                        Program.customers[j] = Program.customers[j + 1];

                    Program.customerCount--;
                    Program.customers[Program.customerCount] = null;
                    isFound = true;
                    Console.WriteLine("✅ Customer deleted successfully.");
                    return;
                }

                if (!isFound)
                    Console.WriteLine("Customer not Found.");
            }
        }

        // For Add Product to Cart
        public void AddToCart()
        {
            bool isFound = false;
            Console.WriteLine("Enter the Product Code: ");
            int productCode;

            if (!int.TryParse(Console.ReadLine(), out productCode))
            {
                Console.WriteLine("❌ Invalid Product Code");
                return;
            }


            Console.WriteLine("Enter the Quantity to add: ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
            {
                Console.WriteLine("❌ Invalid Quantity");
                return;
            }


            for (int i = 0; i < Program.productCount; i++)
            {
                if (Program.products[i].ProductCode == productCode && Program.products[i].Quantity >= quantity)
                {
                    Program.cart[Program.cartCount++] = new CartItem
                    {
                        ProductCode = productCode,
                        Name = Program.products[i].Name,
                        Price = Program.products[i].Price,
                        Quantity = quantity
                    };


                    Program.products[i].Quantity -= quantity;
                    Console.WriteLine("Added to cart");
                    isFound = true;
                    return;
                }
            }

            if(!isFound)
                Console.WriteLine("Product not found or insufficient stock");
        }

        // For Remove Product from cart
        public void RemoveFromCart()
        {
            bool isFound = false;
            Console.WriteLine("Enter the product code to remove item from the cart.");
            int code;
            if (!int.TryParse(Console.ReadLine(), out code))
            {
                Console.WriteLine("❌ Invalid Product Code");
                return;
            }

            for (int i = 0; i < Program.cartCount; i++)
            {
                if (Program.cart[i].ProductCode == code)
                {
                    for (int j = i; j < Program.cartCount - 1; j++)
                        Program.cart[j] = Program.cart[j + 1];

                    Program.cartCount--;
                    Program.cart[Program.cartCount] = null;
                    isFound = true;
                    Console.WriteLine("Item removed successfully.");
                    return;
                }
            }

            if (!isFound)
                Console.WriteLine("Item not Found.");
        }

        // View items in the cart
        public void ViewCart()
        {
            if (Program.cartCount == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            } 
            Console.WriteLine("Product Code | Name | Price | Quantity | Amount");
            for(int i = 0; i < Program.cartCount; i++)
                Console.WriteLine($"{Program.cart[i].ProductCode} | {Program.cart[i].Name} | {Program.cart[i].Price} | {Program.cart[i].Quantity} | {Program.cart[i].Amount}");
        }

        // Generate Bill
        public void GenerateBill()
        {
            decimal total = 0;
            Console.WriteLine("========= BILL =========\nProduct | Qty | Price | Amount");
            for(int i = 0; i < Program.cartCount; i++)
            {
                Console.WriteLine($"{Program.cart[i].Name} | {Program.cart[i].Quantity} | {Program.cart[i].Price} | {Program.cart[i].Amount}");
                total += Program.cart[i].Amount;
            }
            Console.WriteLine($"--------------------------------\nTotal Bill Amount: {total}\n==============================");

            Program.cartCount = 0;
            Array.Clear(Program.cart, 0, Program.cart.Length);

        }
    }
}

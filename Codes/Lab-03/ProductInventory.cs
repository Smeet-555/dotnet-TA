using System;
using System.Collections.Generic;

namespace Lab03
{
    public class ProductInventory
    {
        public class Product
        {
            public string Name;
            public double Price;
            public int Stock;
        }

        public static void Run()
        {
            Dictionary<string, Product> catalog = new Dictionary<string, Product>();

            while (true)
            {
                Console.WriteLine("Product Catalog and Inventory");
                Console.WriteLine();
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Update Stock");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Generate Bill");
                Console.WriteLine("5. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddProduct(catalog);
                        break;
                    case 2:
                        UpdateStock(catalog);
                        break;
                    case 3:
                        SearchProduct(catalog);
                        break;
                    case 4:
                        GenerateBill(catalog);
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        public static void AddProduct(Dictionary<string, Product> catalog)
        {
            Console.WriteLine("Add Product");
            Console.WriteLine();

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Price: ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Stock Quantity: ");
            int stock = Convert.ToInt32(Console.ReadLine());

            Product product = new Product
            {
                Name = name,
                Price = price,
                Stock = stock
            };

            if (catalog.ContainsKey(name))
            {
                catalog[name] = product;
                Console.WriteLine("Product updated successfully.");
            }
            else
            {
                catalog.Add(name, product);
                Console.WriteLine("Product added successfully.");
            }
        }

        public static void UpdateStock(Dictionary<string, Product> catalog)
        {
            Console.WriteLine("Update Stock");
            Console.WriteLine();

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            if (catalog.ContainsKey(name))
            {
                Console.Write("Enter new Stock Quantity: ");
                int stock = Convert.ToInt32(Console.ReadLine());

                catalog[name].Stock = stock;
                Console.WriteLine("Stock updated successfully.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public static void SearchProduct(Dictionary<string, Product> catalog)
        {
            Console.WriteLine("Search Product");
            Console.WriteLine();

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            if (catalog.ContainsKey(name))
            {
                Product product = catalog[name];
                Console.WriteLine("Product Found:");
                Console.WriteLine($"Name: {product.Name}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Stock: {product.Stock}");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public static void GenerateBill(Dictionary<string, Product> catalog)
        {
            Console.WriteLine("Generate Bill");
            Console.WriteLine();

            List<string> purchasedItems = new List<string>();
            double total = 0;

            while (true)
            {
                Console.Write("Enter Product Name (or 'done' to finish): ");
                string name = Console.ReadLine();

                if (name.ToLower() == "done")
                {
                    break;
                }

                if (catalog.ContainsKey(name))
                {
                    Product product = catalog[name];

                    Console.Write("Enter Quantity: ");
                    int quantity = Convert.ToInt32(Console.ReadLine());

                    if (quantity <= product.Stock)
                    {
                        purchasedItems.Add(name);
                        total += product.Price * quantity;
                        catalog[name].Stock -= quantity;
                        Console.WriteLine($"Added {quantity} x {name} to bill.");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient stock.");
                    }
                }
                else
                {
                    Console.WriteLine("Product not found.");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Bill Summary");
            Console.WriteLine($"Total Amount: {total}");

            Console.Write("Enter discount percentage (0 if no discount): ");
            double discountPercent = Convert.ToDouble(Console.ReadLine());

            double discountAmount = total * (discountPercent / 100);
            double finalTotal = total - discountAmount;

            Console.WriteLine($"Discount: {discountAmount}");
            Console.WriteLine($"Final Amount: {finalTotal}");
        }
    }
}

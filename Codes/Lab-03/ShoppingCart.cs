using System;
using System.Collections.Generic;

namespace Lab03
{
    public class ShoppingCart
    {
        public class CartItem
        {
            public string ProductName;
            public double Price;
            public int Quantity;
        }

        public static void Run()
        {
            List<CartItem> cart = new List<CartItem>();

            while (true)
            {
                Console.WriteLine("Shopping Cart");
                Console.WriteLine();
                Console.WriteLine("1. Add Item");
                Console.WriteLine("2. Remove Item");
                Console.WriteLine("3. View Cart");
                Console.WriteLine("4. Calculate Total");
                Console.WriteLine("5. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddItem(cart);
                        break;
                    case 2:
                        RemoveItem(cart);
                        break;
                    case 3:
                        ViewCart(cart);
                        break;
                    case 4:
                        CalculateTotal(cart);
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

        public static void AddItem(List<CartItem> cart)
        {
            Console.WriteLine("Add Item");
            Console.WriteLine();

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Price: ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            CartItem item = new CartItem
            {
                ProductName = name,
                Price = price,
                Quantity = quantity
            };

            cart.Add(item);
            Console.WriteLine("Item added to cart.");
        }

        public static void RemoveItem(List<CartItem> cart)
        {
            Console.WriteLine("Remove Item");
            Console.WriteLine();

            Console.Write("Enter Product Name to remove: ");
            string name = Console.ReadLine();

            CartItem item = cart.Find(i => i.ProductName == name);

            if (item != null)
            {
                cart.Remove(item);
                Console.WriteLine("Item removed from cart.");
            }
            else
            {
                Console.WriteLine("Item not found in cart.");
            }
        }

        public static void ViewCart(List<CartItem> cart)
        {
            Console.WriteLine("View Cart");
            Console.WriteLine();

            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            foreach (CartItem item in cart)
            {
                Console.WriteLine($"Product: {item.ProductName}");
                Console.WriteLine($"Price: {item.Price}");
                Console.WriteLine($"Quantity: {item.Quantity}");
                Console.WriteLine($"Subtotal: {item.Price * item.Quantity}");
                Console.WriteLine();
            }
        }

        public static void CalculateTotal(List<CartItem> cart)
        {
            Console.WriteLine("Calculate Total");
            Console.WriteLine();

            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            double total = 0;

            foreach (CartItem item in cart)
            {
                total += item.Price * item.Quantity;
            }

            Console.WriteLine($"Subtotal: {total}");

            Console.Write("Enter discount percentage (0 if no discount): ");
            double discountPercent = Convert.ToDouble(Console.ReadLine());

            double discountAmount = total * (discountPercent / 100);
            double finalTotal = total - discountAmount;

            Console.WriteLine($"Discount: {discountAmount}");
            Console.WriteLine($"Final Total: {finalTotal}");
        }
    }
}

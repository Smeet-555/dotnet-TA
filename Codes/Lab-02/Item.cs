using System;

namespace Lab02
{
    public class Item
    {
        public int Item_Code;
        public string Item_Name;
        public int Stock_Quantity;

        public Item(int itemCode, string itemName, int stockQuantity)
        {
            Item_Code = itemCode;
            Item_Name = itemName;
            Stock_Quantity = stockQuantity;
        }

        public void DisplayItemDetails()
        {
            Console.WriteLine($"Item Code: {Item_Code}");
            Console.WriteLine($"Item Name: {Item_Name}");
            Console.WriteLine($"Stock Quantity: {Stock_Quantity}");
        }

        public static void Run()
        {
            Console.WriteLine("Supermarket Inventory");
            Console.WriteLine("Enter details of 10 items.");
            Console.WriteLine();

            Item[] items = new Item[10];

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Item {i + 1}");

                Console.Write("Enter Item Code: ");
                int itemCode = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Item Name: ");
                string itemName = Console.ReadLine();

                Console.Write("Enter Stock Quantity: ");
                int stockQuantity = Convert.ToInt32(Console.ReadLine());

                items[i] = new Item(itemCode, itemName, stockQuantity);
                Console.WriteLine();
            }

            Console.WriteLine("Inventory Details");
            for (int i = 0; i < 10; i++)
            {
                items[i].DisplayItemDetails();
                Console.WriteLine();
            }
        }
    }
}

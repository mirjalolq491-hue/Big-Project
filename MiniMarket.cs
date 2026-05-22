using System;
using System.Collections.Generic;
using System.Text;

namespace Big_Project
{
    public class MiniMarket
    {
        string[] products = new string[100];
        int[] stocks = new int[100];
        int count = 0;

        public void AddProduct()
        {
            Console.Write("Product name: ");
            products[count] = Console.ReadLine();

            Console.Write("Stock: ");
            stocks[count] = Convert.ToInt32(Console.ReadLine());

            count++;
        }

        public void ShowProducts()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(i + ". " + products[i] + " - " + stocks[i]);
            }

            Console.ReadKey();
        }

        public void Menu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== MINI MARKET ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Show Products");
                Console.WriteLine("0. Back");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                    AddProduct();

                else if (choice == 2)
                    ShowProducts();

                else if (choice == 0)
                    break;
            }
        }
    }
}
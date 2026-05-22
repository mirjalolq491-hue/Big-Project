using System;
using System.Collections.Generic;
using System.Text;

public class CarRental
{
    string[] cars = new string[100];
    bool[] rented = new bool[100];
    int count = 0;

    public void AddCar()
    {
        Console.Write("Car name: ");
        cars[count] = Console.ReadLine();

        rented[count] = false;

        count++;
    }

    public void ShowCars()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(cars[i] + " - " +
            (rented[i] ? "Rented" : "Available"));
        }

        Console.ReadKey();
    }

    public void Menu()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=== CAR RENTAL ===");
            Console.WriteLine("1. Add Car");
            Console.WriteLine("2. Show Cars");
            Console.WriteLine("0. Back");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
                AddCar();

            else if (choice == 2)
                ShowCars();

            else if (choice == 0)
                break;
        }
    }
}
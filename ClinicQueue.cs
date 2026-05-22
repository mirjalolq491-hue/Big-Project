using System;
using System.Collections.Generic;
using System.Text;


public class ClinicQueue
{
    string[] patients = new string[100];
    int count = 0;

    public void AddPatient()
    {
        Console.Write("Patient name: ");
        patients[count] = Console.ReadLine();

        count++;
    }

    public void ShowPatients()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine((i + 1) + ". " + patients[i]);
        }

        Console.ReadKey();
    }

    public void Menu()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=== CLINIC QUEUE ===");
            Console.WriteLine("1. Add Patient");
            Console.WriteLine("2. Show Queue");
            Console.WriteLine("0. Back");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
                AddPatient();

            else if (choice == 2)
                ShowPatients();

            else if (choice == 0)
                break;
        }
    }
}
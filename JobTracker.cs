using System;
using System.Collections.Generic;
using System.Text;

namespace Big_Project
{
    public class JobTracker
    {
        string[] jobs = new string[100];
        string[] candidates = new string[100];
        int count = 0;

        public void AddApplication()
        {
            Console.Write("Job: ");
            jobs[count] = Console.ReadLine();

            Console.Write("Candidate: ");
            candidates[count] = Console.ReadLine();

            count++;
        }

        public void ShowApplications()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(jobs[i] + " - " + candidates[i]);
            }

            Console.ReadKey();
        }

        public void Menu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== JOB TRACKER ===");
                Console.WriteLine("1. Add Application");
                Console.WriteLine("2. Show Applications");
                Console.WriteLine("0. Back");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                    AddApplication();

                else if (choice == 2)
                    ShowApplications();

                else if (choice == 0)
                    break;
            }
        }
    }
}
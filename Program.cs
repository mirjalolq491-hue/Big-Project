using System;

namespace Big_Project
{
    internal class Program
    {
        public Program()
        {
        }

        private static void Main()
        {
            MiniMarket market = new MiniMarket();
            StudentSystem student = new StudentSystem();
            CarRental car = new CarRental();
            ClinicQueue clinic = new ClinicQueue();
            JobTracker job = new JobTracker();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Mini Market");
                Console.WriteLine("2. Student System");
                Console.WriteLine("3. Car Rental");
                Console.WriteLine("4. Clinic Queue");
                Console.WriteLine("5. Job Tracker");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        market.Menu();
                        break;

                    case 2:
                        student.Menu();
                        break;

                    case 3:
                        car.Menu();
                        break;

                    case 4:
                        clinic.Menu();
                        break;

                    case 5:
                        job.Menu();
                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}
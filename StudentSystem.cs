using System;
using System.Collections.Generic;
using System.Text;

public class StudentSystem
{
    string[] students = new string[100];
    int[] marks = new int[100];
    int count = 0;

    public void AddStudent()
    {
        Console.Write("Student name: ");
        students[count] = Console.ReadLine();

        Console.Write("Mark: ");
        marks[count] = Convert.ToInt32(Console.ReadLine());

        count++;
    }

    public void ShowStudents()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(students[i] + " - " + marks[i]);
        }

        Console.ReadKey();
    }

    public void Menu()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=== STUDENT SYSTEM ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show Students");
            Console.WriteLine("0. Back");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
                AddStudent();

            else if (choice == 2)
                ShowStudents();

            else if (choice == 0)
                break;
        }
    }
}
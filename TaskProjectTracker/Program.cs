
using System;

namespace TaskProjectTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonTaskRepository repository = new JsonTaskRepository();
            ActivityLogger logger = new ActivityLogger();
            TaskManager manager = new TaskManager(repository, logger);

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==============================================");
                Console.WriteLine("          TASK & PROJECT TRACKER");
                Console.WriteLine("==============================================");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("           PROJECT MANAGEMENT CONSOLE");
                Console.ResetColor();

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(" 1. TASK MANAGEMENT");
                Console.ResetColor();

                Console.WriteLine("    1. Create New Task");
                Console.WriteLine("    2. View All Tasks");
                Console.WriteLine("    3. Update Task");
                Console.WriteLine("    4. Delete Task");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n 2. SEARCH & SORT");
                Console.ResetColor();

                Console.WriteLine("    5. Search Tasks");
                Console.WriteLine("    6. Sort Tasks");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n 3. REPORTS & ACTIVITY");
                Console.ResetColor();

                Console.WriteLine("    7. Generate Reports");
                Console.WriteLine("    8. View Activity Log");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  0. Exit Application");
                Console.ResetColor();

                Console.WriteLine("\n==============================================");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" Enter your choice: ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\nOpening Create Task...");
                        break;

                    case "2":
                        Console.WriteLine("\nOpening View Tasks...");
                        break;

                    case "3":
                        Console.WriteLine("\nOpening Update Task...");
                        break;

                    case "4":
                        Console.WriteLine("\nOpening Delete Task...");
                        break;

                    case "5":
                        Console.WriteLine("\nOpening Search Tasks...");
                        break;

                    case "6":
                        Console.WriteLine("\nOpening Sort Tasks...");
                        break;

                    case "7":
                        Console.WriteLine("\nOpening Reports...");
                        break;

                    case "8":
                        Console.WriteLine("\nOpening Activity Log...");
                        break;

                    case "0":
                        running = false;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(
                            "\nThank you for using Task & Project Tracker!");
                        Console.ResetColor();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        Console.ResetColor();
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}

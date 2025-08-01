using System;                    
using grading_application;      

namespace grading_application
{
    // Entry point of the application
    class Program
    {
        static void Main(string[] args)
        {
            // Set the console window title
            Console.Title = "Console-Based Grading Application";

            // Instantiate StudentManager, pointing to the folder where records are stored
            StudentManager manager = new StudentManager(@"D:\Grading Application");

            // Start the main menu loop
            manager.Run();
        }
    }
}
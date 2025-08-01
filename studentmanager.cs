using System;       


namespace grading_application
{
    // Handles creation, marking, updating, and displaying of student records
    public class StudentManager
    {
        private readonly string _basePath;  // Folder path where .txt files are stored

        // Constructor: accept folder path and ensure it exists
        public StudentManager(string basePath)
        {
            _basePath = basePath;
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        // Main menu loop
        public void Run()
        {
            while (true)
            {
                // Display options
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Create new student record");
                Console.WriteLine("2. Enter marks");
                Console.WriteLine("3. Update student marks");
                Console.WriteLine("4. Show student record");
                Console.WriteLine("5. Quit");
                Console.Write("Select (1-5): ");

                string choice = Console.ReadLine();

                // Route to appropriate method
                if (choice == "1")
                    CreateStudent();
                else if (choice == "2")
                    EnterMarks(false);   // false = new entry
                else if (choice == "3")
                    EnterMarks(true);    // true  = update existing
                else if (choice == "4")
                    ShowRecord();
                else if (choice == "5")
                    break;               // exit loop
                else
                    Console.WriteLine("Invalid choice."); // input validation
            }
        }

        // Creates a new student record file
        private void CreateStudent()
        {
            // Generate a unique 8-digit ID
            string id = GenerateUniqueId();
            Console.WriteLine($"Generated Student ID: {id}");

            // Prompt for name
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            // Confirm before creating file
            Console.Write($"Are you sure you want to create student '{name}' with ID {id}? (Y/N): ");
            string confirm = Console.ReadLine().Trim().ToUpper();

            if (confirm != "Y")
            {
                Console.WriteLine("Student creation cancelled.");
                return;  // abort creation
            }

            // Build file path and write initial record
            string filePath = Path.Combine(_basePath, id + ".txt");
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Student ID: " + id);
                sw.WriteLine("Name: " + name);
            }

            Console.WriteLine("✅ Student record created successfully.");
        }

        // Generates a non-colliding 8-digit ID by checking existing files
        private string GenerateUniqueId()
        {
            Random rand = new Random();
            string id;
            do
            {
                // rand.Next(10000000,100000000) yields an 8-digit number
                id = rand.Next(10000000, 100000000).ToString();
            }
            while (File.Exists(Path.Combine(_basePath, id + ".txt")));

            return id;
        }

        // Prompts for and saves or updates marks
        private void EnterMarks(bool isUpdate)
        {
            Console.Write("Enter 8-digit student ID: ");
            string id = Console.ReadLine();
            string filePath = Path.Combine(_basePath, id + ".txt");

            // Check record exists
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            // Collect 6 valid marks
            int[] marks = new int[6];
            for (int i = 0; i < 6; i++)
            {
                marks[i] = PromptMark(i + 1);
            }

            // Calculate average and result
            double avg = CalculateAverage(marks);
            string result = avg >= 40 ? "Pass" : "Fail";

            // Append new or updated marks to the file
            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                sw.WriteLine();  // blank line separator
                sw.WriteLine(isUpdate ? "--- Updated Marks ---" : "--- New Marks ---");
                for (int i = 0; i < 6; i++)
                {
                    sw.WriteLine($"Mark {i + 1}: {marks[i]}");
                }
                sw.WriteLine($"Average: {avg:F2}");
                sw.WriteLine($"Result: {result}");
            }

            // Feedback to user
            Console.WriteLine($"{(isUpdate ? "Updated" : "Entered")} successfully. Avg: {avg:F2}, Result: {result}");
        }

        // Displays a student’s entire record file
        private void ShowRecord()
        {
            Console.Write("Enter 8-digit student ID: ");
            string id = Console.ReadLine();
            string filePath = Path.Combine(_basePath, id + ".txt");

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.WriteLine("\n--- Student Record ---");
            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            Console.WriteLine("--- End of Record ---\n");
        }

        // Validates and returns a single mark between 0 and 100
        private int PromptMark(int index)
        {
            int mark;
            bool isValid = false;

            do
            {
                Console.Write($"Enter mark {index} (0-100): ");
                string input = Console.ReadLine();

                // Ensure numeric and within range
                if (!int.TryParse(input, out mark) || mark < 0 || mark > 100)
                    Console.WriteLine("❌ Invalid input. Please enter a number between 0 and 100.");
                else
                    isValid = true;
            }
            while (!isValid);

            return mark;
        }

        // Computes the average of an array of marks
        private double CalculateAverage(int[] marks)
        {
            int sum = 0;
            for (int i = 0; i < marks.Length; i++)
            {
                sum += marks[i];
            }
            return (double)sum / marks.Length;
        }
    }
}

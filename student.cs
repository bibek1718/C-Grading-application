using System; 

namespace grading_application
{
    // Represents a student and their data
    public class Student
    {
        public string Id;          // 8-digit unique identifier
        public string Name;        // Student’s name
        public int[] Marks = new int[6]; // Array to hold exactly 6 marks
        public double Average;     // Computed average of the marks
        public string Result;      // "Pass" or "Fail" based on Average

        // Constructor: initialize Id and Name when creating a new Student object
        public Student(string id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

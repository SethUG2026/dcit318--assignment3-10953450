using System;
using System.Collections.Generic;
using System.IO;
using Question4_StudentGrades.Exceptions;
using Question4_StudentGrades.Models;
using Question4_StudentGrades.Processor;

namespace Question4_StudentGrades
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                string input = "students_input.txt";
                string output = "students_report.txt";

                var sample = new List<string> {
                    "101, Alice Smith, 84",
                    "102, Bob Johnson, 73",
                    "103, Kwesi Appiah, 59",
                    "104, Ama Serwaa, 45"
                };

                // Create a small sample input if file doesn't exist
                if (!File.Exists(input))
                    File.WriteAllLines(input, sample);

                var processor = new StudentResultProcessor();
                var students = processor.ReadStudentsFromFile(input);
                processor.WriteReportToFile(students, output);

                Console.WriteLine($"Report written to {output}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing field: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}

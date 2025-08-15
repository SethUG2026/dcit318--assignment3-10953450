using System;
using System.Collections.Generic;
using System.IO;
using Question4_StudentGrades.Models;
using Question4_StudentGrades.Exceptions;

namespace Question4_StudentGrades.Processor
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using (var reader = new StreamReader(inputFilePath))
            {
                string? line;
                int lineNo = 0;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNo++;
                    var parts = line.Split(',');
                    if (parts.Length < 3)
                        throw new MissingFieldException($"Line {lineNo}: Expected 3 fields but got {parts.Length}.");

                    if (!int.TryParse(parts[0].Trim(), out int id))
                        throw new InvalidScoreFormatException($"Line {lineNo}: Invalid ID format: '{parts[0]}'");

                    string name = parts[1].Trim();

                    if (!int.TryParse(parts[2].Trim(), out int score))
                        throw new InvalidScoreFormatException($"Line {lineNo}: Invalid score format: '{parts[2]}'");

                    students.Add(new Student { Id = id, FullName = name, Score = score });
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                foreach (var s in students)
                {
                    writer.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
                }
            }
        }
    }
}

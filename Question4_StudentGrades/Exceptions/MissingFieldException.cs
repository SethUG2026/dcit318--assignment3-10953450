using System;

namespace Question4_StudentGrades.Exceptions
{
    public class MissingFieldException : Exception
    {
        public MissingFieldException(string message) : base(message) { }
    }
}

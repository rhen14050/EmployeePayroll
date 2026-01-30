using System;

// Generate Employee Number Helper
namespace EmployeePayroll.Helpers
{
    public static class EmployeeHelper
    {
        public static string GenerateEmployeeNumber(string firstName, string lastName, DateTime birthday)
        {
            // Take first 3 letters of first name
            string initials = (firstName.Length >= 3 ? firstName.Substring(0, 3) : firstName).ToUpper();

            // Generate random 5-digit number
            Random rnd = new Random();
            int randNum = rnd.Next(0, 100000); // 0 to 99999
            string randNumPadded = randNum.ToString("D5"); // pad with zeros

            // Format DOB as ddMMMyyyy
            string dobStr = birthday.ToString("ddMMMyyyy");

            return $"{initials}{randNumPadded}-{dobStr}";
        }
    }
}
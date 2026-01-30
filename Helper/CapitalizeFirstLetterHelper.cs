using System;

// for making first letter input capitalized
namespace EmployeePayroll.Helpers
{
    public static class CapitalizeFirstLetter
    {
        public static string Capitalize(string value)
{
            if (string.IsNullOrWhiteSpace(value)) return value;

            return string.Join(" ", value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }
    }
}

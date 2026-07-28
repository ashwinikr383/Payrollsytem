using System;
using System.Collections.Generic;

namespace PayrollSystem
{
    // Step 1: Interface
    public interface IPayable 
    { 
        decimal GetPay(); 
    }

    // Step 2: Abstract Base Class (Inheritance)
    public abstract class Employee : IPayable 
    {
        public int Id { get; set; } // Added Emp ID
        public string Name { get; set; }
        public abstract decimal GetPay(); // Polymorphic method
    }

    // Step 3a: Full-Time Employee Class
    public class FullTime : Employee 
    {
        public decimal Salary { get; set; }
        public override decimal GetPay() => Salary;
    }

    // Step 3b: Part-Time Employee Class
    public class PartTime : Employee 
    {
        public decimal Rate { get; set; }
        public decimal Hours { get; set; }
        public override decimal GetPay() => Rate * Hours;
    }

    // Step 4: Main Program
    public class Program 
    {
        public static void Main() 
        {
            List<IPayable> staff = new List<IPayable>();

            int total = ReadInt("Enter total number of employees: ", min: 1);

            for (int i = 0; i < total; i++) 
            {
                Console.WriteLine($"\n--- Employee #{i + 1} ---");
                int type = ReadInt("Type (1 for Full-Time, 2 for Part-Time): ", allowedValues: new[] { 1, 2 });
                int id = ReadInt("Enter Employee ID: ", min: 1); // Input for ID
                string name = ReadNonEmptyString("Enter Name: ");

                if (type == 1) 
                {
                    decimal salary = ReadDecimal("Enter Monthly Salary: ");
                    staff.Add(new FullTime { Id = id, Name = name, Salary = salary });
                } 
                else 
                {
                    decimal rate = ReadDecimal("Enter Hourly Rate: ");
                    decimal hours = ReadDecimal("Enter Hours Worked: ");
                    staff.Add(new PartTime { Id = id, Name = name, Rate = rate, Hours = hours });
                }
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("              PAYROLL SLIPS               ");
            Console.WriteLine("==========================================");

            foreach (IPayable item in staff) 
            {
                var emp = item as Employee;
                // Displays ID alongside Name and calculated Pay
                Console.WriteLine($"[ID: {emp?.Id,3}]  {emp?.Name ?? "Unknown",-15} | Pay: ${item.GetPay():F2}");
            }

            Console.WriteLine("\nPayroll complete. Press any key to exit.");
            Console.ReadKey();
        }

        private static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue, int[] allowedValues = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max && (allowedValues == null || Array.Exists(allowedValues, x => x == value)))
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid number.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid positive amount.");
            }
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Please enter a non-empty value.");
            }
        }
    }
}
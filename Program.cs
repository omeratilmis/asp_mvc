using System;
using System.Collections.Generic;
using System.Globalization;

namespace CarInsuranceConsole
{
    // Represents a single insurance applicant (insuree)
    public class Insuree
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }

        public int Age { get; set; }
        public int CarYear { get; set; }
        public string CarMake { get; set; }
        public string CarModel { get; set; }

        public bool DUI { get; set; }
        public int SpeedingTickets { get; set; }
        public bool CoverageType { get; set; } // true = full coverage, false = liability

        public decimal Quote { get; set; }
    }

    public class Program
    {
        // In-memory list to simulate database storage for admin view
        private static readonly List<Insuree> Insurees = new List<Insuree>();

        public static void Main(string[] args)
        {
            // Main application loop
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Car Insurance Quote System ===");
                Console.WriteLine("1 - Create new quote");
                Console.WriteLine("2 - Admin: Show all quotes");
                Console.WriteLine("3 - Exit");
                Console.Write("Select an option: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        CreateQuote();
                        break;
                    case "2":
                        ShowAdminView();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Handles user input and quote creation
        private static void CreateQuote()
        {
            Console.Clear();
            Console.WriteLine("=== Create New Quote ===");

            // User details
            Console.Write("First name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last name: ");
            string lastName = Console.ReadLine();

            Console.Write("Email address: ");
            string email = Console.ReadLine();

            // Age (instead of DateOfBirth for simplicity)
            int age = ReadInt("Age (years): ");

            // Car information
            int carYear = ReadInt("Car year (e.g. 2015): ");

            Console.Write("Car make (e.g. Porsche): ");
            string carMake = Console.ReadLine();

            Console.Write("Car model (e.g. 911 Carrera): ");
            string carModel = Console.ReadLine();

            // Tickets, DUI, coverage
            int tickets = ReadInt("Number of speeding tickets: ");
            bool hasDui = ReadBool("Has DUI? (y/n): ");
            bool fullCoverage = ReadBool("Full coverage? (y = full, n = liability): ");

            // Create insuree object
            var insuree = new Insuree
            {
                FirstName = firstName,
                LastName = lastName,
                EmailAddress = email,
                Age = age,
                CarYear = carYear,
                CarMake = carMake,
                CarModel = carModel,
                SpeedingTickets = tickets,
                DUI = hasDui,
                CoverageType = fullCoverage
            };

            // Calculate quote and store it
            insuree.Quote = CalculateQuote(insuree);

            // Save to in-memory list (simulating database)
            Insurees.Add(insuree);

            Console.WriteLine();
            Console.WriteLine("Quote successfully created!");
            Console.WriteLine($"Customer: {insuree.FirstName} {insuree.LastName}");
            Console.WriteLine($"Email: {insuree.EmailAddress}");
            Console.WriteLine($"Monthly quote: {insuree.Quote.ToString("C", CultureInfo.CurrentCulture)}");

            Console.WriteLine();
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();
        }

        // Shows all quotes (admin view)
        private static void ShowAdminView()
        {
            Console.Clear();
            Console.WriteLine("=== Admin - All Quotes ===");
            Console.WriteLine();

            if (Insurees.Count == 0)
            {
                Console.WriteLine("No quotes found.");
            }
            else
            {
                // Simple table output
                Console.WriteLine("{0,-15} {1,-15} {2,-30} {3,10}", "First Name", "Last Name", "Email", "Quote");
                Console.WriteLine(new string('-', 75));

                foreach (var insuree in Insurees)
                {
                    Console.WriteLine(
                        "{0,-15} {1,-15} {2,-30} {3,10}",
                        insuree.FirstName,
                        insuree.LastName,
                        insuree.EmailAddress,
                        insuree.Quote.ToString("C", CultureInfo.CurrentCulture)
                    );
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();
        }

        // Calculates the monthly quote based on the given business rules
        private static decimal CalculateQuote(Insuree insuree)
        {
            decimal quote = 50m; // Base monthly quote

            // Age-based pricing
            if (insuree.Age <= 18)
            {
                // 18 or under
                quote += 100m;
            }
            else if (insuree.Age >= 19 && insuree.Age <= 25)
            {
                quote += 50m;
            }
            else if (insuree.Age >= 26)
            {
                quote += 25m;
            }

            // Car year pricing
            if (insuree.CarYear < 2000)
            {
                quote += 25m;
            }

            if (insuree.CarYear > 2015)
            {
                quote += 25m;
            }

            // Car make and model pricing (Porsche and Porsche 911 Carrera)
            if (!string.IsNullOrWhiteSpace(insuree.CarMake) &&
                insuree.CarMake.Trim().ToLowerInvariant() == "porsche")
            {
                quote += 25m;

                if (!string.IsNullOrWhiteSpace(insuree.CarModel) &&
                    insuree.CarModel.Trim().ToLowerInvariant() == "911 carrera")
                {
                    // Additional amount for Porsche 911 Carrera
                    quote += 25m;
                }
            }

            // Speeding tickets pricing
            quote += insuree.SpeedingTickets * 10m;

            // DUI adjustment (25% increase)
            if (insuree.DUI)
            {
                quote += quote * 0.25m;
            }

            // CoverageType: true = full coverage -> 50% increase
            if (insuree.CoverageType)
            {
                quote += quote * 0.50m;
            }

            return quote;
        }

        // Reads an integer value from the console with validation
        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        // Reads a boolean (yes/no) from the console with validation
        private static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (input == "y" || input == "yes")
                {
                    return true;
                }

                if (input == "n" || input == "no")
                {
                    return false;
                }

                Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
            }
        }
    }
}

namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1 ----
            Student student1 = new Student();
            student1.Name = "Amina";
            student1.Age = 20;
            student1.Course = "Computing";

            Student student2 = new();
            student2.Name = "Ravi";
            student2.Age = 21;
            student2.Course = "Business";

            Student.StudentCount = 2;

            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            Console.WriteLine();

            // ---- Task 2 ----
            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(7, 3);
            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");
            Console.WriteLine();

            // ---- Task 5 ----
            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ?? "";

            DayType dayType =
                day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
                    ? DayType.Weekend
                    : DayType.Weekday;

            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                Title = "The Lord of the Rings",
                Price = 19.99
            };

            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();

            // ---- Task 6 ----
            int marks = ReadNumber("Enter marks: ");
            int total = ReadNumber("Enter total: ");

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                double buggyPercentage = marks / total * 100;
                double correctPercentage = (double)marks / total * 100;

                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
            }

            Console.WriteLine();
            Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

            static int ReadNumber(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out int value) && value >= 0)
                    {
                        return value;
                    }

                    Console.WriteLine("Please enter a valid whole number.");
                }
            }
        }
    }
}


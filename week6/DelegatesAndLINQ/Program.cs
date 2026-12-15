namespace DelegatesAndLINQ
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1 ----
            Rectangle rectangle = new Rectangle();
            rectangle.Length = 10;
            rectangle.Breadth = 5;

            Console.WriteLine(rectangle.ShowDetails());
            Console.WriteLine($"Area: {rectangle.GetArea()}");
            Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
            Console.WriteLine();

            // ---- Task 2 ----
            List<int> numbers = [1, 2, 3, 4, 5];
            var squaredNumbers = numbers.Select(n => n * n);
            Console.WriteLine($"Squared: {string.Join(", ", squaredNumbers)}");

            List<Book> books =
            [
                new Book("Clean Code", 2500),
                new Book("The Pragmatic Programmer", 3200),
                new Book("Head First C#", 950),
                new Book("LINQ in Action", 1100),
                new Book("C# 14 in Depth", 800)
            ];

            var premiumBooks = books.Where(b => b.Price > 1000);
            Console.WriteLine("Premium books (Rs. 1000+):");
            foreach (Book book in premiumBooks)
            {
                Console.WriteLine($"  {book.Title} — Rs. {book.Price}");
            }

            List<Student> students =
            [
                new Student("Shyam"),
                new Student("Hari"),
                new Student("Ram"),
                new Student("Aashish"),
                new Student("Rasmita"),
                new Student("Nisha"),
                new Student("Manish"),
                new Student("Gita"),
                new Student("Bikash"),
                new Student("Chandra")
            ];

            var sortedNames = students
                .Select(s => s.Name)
                .OrderBy(name => name);

            Console.WriteLine($"AAA scholarship order: {string.Join(", ", sortedNames)}");
            Console.WriteLine();

            // ---- Task 3 ----
            List<CashierSales> sales =
            [
                new CashierSales("Anita", 12500),
                new CashierSales("Bikash", 9800),
                new CashierSales("Chandra", 15400),
                new CashierSales("Deepa", 7200),
                new CashierSales("Esan", 11100)
            ];

            Console.WriteLine($"Cashiers: {sales.Count()}, Total sales: Rs. {sales.Sum(s => s.SalesAmount)}");
            Console.WriteLine($"Highest: Rs. {sales.Max(s => s.SalesAmount)}, " +
                              $"Lowest: Rs. {sales.Min(s => s.SalesAmount)}, " +
                              $"Average: Rs. {sales.Average(s => s.SalesAmount):F2}");

            List<Applicant> applicants =
            [
                new Applicant("Abinash", 17),
                new Applicant("Binita", 22),
                new Applicant("Chetan", 15),
                new Applicant("Diksha", 19)
            ];

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);
            Console.WriteLine($"Any applicant under 18: {anyUnder18}");
            Console.WriteLine($"Every applicant above 16: {allAbove16}");

            List<Song> songs =
            [
                new Song("Brown Munde", 182),
                new Song("Sajna", 245),
                new Song("Aaj Ki Raat", 300),
                new Song("Interstellar Theme", 420),
                new Song("Deep Focus", 750)
            ];

            Console.WriteLine($"First song: {songs.First().Describe()}");
            Console.WriteLine($"Last song: {songs.Last().Describe()}");
            Console.WriteLine($"First song above 4 minutes: " +
                              $"{songs.FirstOrDefault(s => s.DurationSeconds > 240)?.Describe() ?? "none"}");
            Console.WriteLine($"Safe pick above 10 minutes: " +
                              $"{songs.FirstOrDefault(s => s.DurationSeconds > 600)?.Describe() ?? "none"}");
            Console.WriteLine();

            // ---- Task 4 ----
            List<TourBooking> bookings =
            [
                new TourBooking("Nisha", "Pokhara", 8500, 3, false),
                new TourBooking("Rajan", "Dubai", 45000, 6, true),
                new TourBooking("Sita", "Chitwan", 12500, 5, false),
                new TourBooking("Tek", "Bali", 78000, 9, true),
                new TourBooking("Manish", "Lumbini", 6000, 2, false),
                new TourBooking("Priya", "Bangkok", 35000, 4, true)
            ];

            var expensiveTours = bookings.Where(b => b.Price > 10000);
            var longTours = bookings.Where(b => b.DurationInDay > 4);
            var premiumTours = bookings.Where(b => b.Price > 10000 && b.DurationInDay > 4);

            Console.WriteLine($"Tours above Rs. 10,000: {string.Join(", ", expensiveTours.Select(b => b.Destination))}");
            Console.WriteLine($"Tours longer than 4 days: {string.Join(", ", longTours.Select(b => b.Destination))}");
            Console.WriteLine();

            // ---- Task 5 ----
            var report = premiumTours
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(r => r.Category)
                .ThenBy(r => r.Price);

            Console.WriteLine("--- Market analysis report ---");
            foreach (var row in report)
            {
                Console.WriteLine($"{row.CustomerName,-8} {row.Destination,-10} {row.Category,-14} Rs. {row.Price}");
            }
            Console.WriteLine();

            // ---- Task 6, part 1 ----
            Calculate calc = Calculator.Add;
            Console.WriteLine($"Add(10, 5) = {calc(10, 5)}");

            calc = Calculator.Subtract;
            Console.WriteLine($"Subtract(10, 5) = {calc(10, 5)}");

            // ---- Task 6, part 2 ----
            double originalPrice = 5000;
            Console.WriteLine($"Original price: Rs. {originalPrice}");
            Console.WriteLine($"Festival (20% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.FestivalDiscount)}");
            Console.WriteLine($"Seasonal (10% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.SeasonalDiscount)}");
            Console.WriteLine($"No discount: Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.NoDiscount)}");
            Console.WriteLine($"Lambda (30% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, p => p * 0.70)}");
            Console.WriteLine();

            // ---- Task 7 ----
            int[] sampleNumbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16];

            Console.WriteLine("Even numbers:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n % 2 == 0);

            Console.WriteLine("Numbers greater than 10:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n > 10);
        }
    }
}

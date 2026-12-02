namespace c__session04_Assingment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01 - Create a one-dimensional array and print the second price
            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);


            // Q02 - Create a 2x2 multidimensional array
            int[,] shelfCopies =
            {
            { 3, 5 },
            { 1, 4 }
        };

            Console.WriteLine(shelfCopies[1, 0]);


            // Q03 - Create and call PrintWelcomeMessage method
            PrintWelcomeMessage();


            // Q04 - Create and call PrintBookTitle method
            PrintBookTitle("Clean Code");


            // Q05 - Pass an int by value
            int pages = 400;

            AddBonusPages(pages);

            Console.WriteLine(pages);


            // Q06 - Modify an array inside a method
            double[] bookPrices = { 25.5, 40.0 };

            ApplyDiscount(bookPrices);

            Console.WriteLine(bookPrices[0]);


            // Q07 - Pass an int by reference using ref
            AddBonusPagesByRef(ref pages);

            Console.WriteLine(pages);


            // Q08 - Replace an array using ref
            ReplaceArray(ref bookPrices);

            Console.WriteLine(bookPrices.Length);


            // Q09 - Use out parameter to get book price
            double price;

            bool found = TryGetPrice("Clean Code", out price);

            if (found)
            {
                Console.WriteLine(price);
            }


            // Q10 - Use optional parameter
            PrintBookInfo("Clean Code");

            PrintBookInfo("Refactoring", 464);


            // Q11 - Use named arguments
            PrintBookInfo(pages: 464, title: "Clean Code");


            // Q12 - Use params to print multiple book titles
            PrintAllTitles("Clean Code",
                           "The Pragmatic Programmer",
                           "Refactoring");
        }


        // Q03 - PrintWelcomeMessage method
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }


        // Q04 - PrintBookTitle method
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }


        // Q05 - Add 50 pages using value parameter
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }


        // Q06 - Subtract 5 from the first price
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }


        // Q07 - Add 50 pages using ref
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }


        // Q08 - Replace array using ref
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }


        // Q09 - Return book price using out parameter
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }


        // Q10 - PrintBookInfo with optional parameter
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book: " + title + ", Pages: " + pages);
        }


        // Q12 - Print all titles using params
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}

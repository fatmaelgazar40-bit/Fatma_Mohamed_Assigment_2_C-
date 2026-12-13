namespace Session04
{
    class Program
    {
        static void Main(string[] args)
        {
            /* 1 */
            double[] itemPrices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(itemPrices[1]);

            /* 2 */
            int[,] stock = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(stock[1, 0]);

            /* 3 */
            Welcome();

            /* 4 */
            BookHeader("Clean Code");

            /* 5 */
            int p1 = 400;
            TryAddFifty(p1);
            Console.WriteLine(p1);
            // output is 400, int is value type so p1 itself isn't touched

            /* 6 */
            double[] pair = new double[] { 25.5, 40.0 };
            MakeDiscount(pair);
            Console.WriteLine(pair[0]);
            // output is 20.5 because array passes reference to same data in memory

            /* 7 */
            int p2 = 400;
            RealAddFifty(ref p2);
            Console.WriteLine(p2);
            // output is 450 here since ref points to p2 itself

            /* 8 */
            SwapPrices(ref pair);
            Console.WriteLine(pair.Length);

            /* 9 */
            BookDetails("Clean Code");
            BookDetails("Atomic Habits", 320);

            /* 10 */
            BookDetails(totalPages: 250, bookName: "Design Patterns");

            // helper local functions
            void Welcome()
            {
                Console.WriteLine("Welcome to the Library!");
            }

            void BookHeader(string bName)
            {
                Console.WriteLine("Book title: " + bName);
            }

            void TryAddFifty(int val)
            {
                val += 50;
            }

            void MakeDiscount(double[] nums)
            {
                nums[0] -= 5;
            }

            void RealAddFifty(ref int val)
            {
                val += 50;
            }

            void SwapPrices(ref double[] nums)
            {
                nums = new double[] { 10.0, 12.5, 15.0 };
            }

            void BookDetails(string bookName, int totalPages = 300)
            {
                Console.WriteLine($"Title: {bookName}, Pages: {totalPages}");
            }
        }
    }
}

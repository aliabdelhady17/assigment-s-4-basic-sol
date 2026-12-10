namespace assigment_s_4_basic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            /*
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            */
            #endregion

            #region Q02
            /*
            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };

            Console.WriteLine(shelfCopies[1, 0]);
            */
            #endregion

            #region Q03
            /*
            PrintWelcomeMessage();
            */
            #endregion

            #region Q04
            /*
            PrintBookTitle("Clean Code");
            */
            #endregion

            #region Q05
            /*
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            */
            #endregion

            #region Q06
            /*
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            */
            #endregion

            #region Q07
            /*
            int pages = 400;
            AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages);
            */
            #endregion

            #region Q08
            /*
            double[] prices = { 25.5, 40.0, 33.75 };
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
            */
            #endregion

            #region Q09
            /*
            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine(price);
            }
            */
            #endregion

            #region Q10
            /*
            PrintBookInfo("Clean Code");
            PrintBookInfo("Clean Code", 464);
            */
            #endregion

            #region Q11
            /*
            PrintBookInfo(pages: 464, title: "Clean Code");
            */
            #endregion

            #region Q12
            /*
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            */
            #endregion
        }

        #region Q03_Method
        /*
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        */
        #endregion

        #region Q04_Method
        /*
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        */
        #endregion

        #region Q05_Method
        /*
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        */
        #endregion

        #region Q06_Method
        /*
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        */
        #endregion

        #region Q07_Method
        /*
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        */
        #endregion

        #region Q08_Method
        /*
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        */
        #endregion

        #region Q09_Method
        /*
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }
        */
        #endregion

        #region Q10_Q11_Method
        /*
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
        */
        #endregion

        #region Q12_Method
        /*
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        */
        #endregion


    }
}

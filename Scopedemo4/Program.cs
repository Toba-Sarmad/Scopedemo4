namespace Scopedemo4
{
    internal class Program
    {
        // Variabel på klass-nivå
        static int score = 95;
        static void Main(string[] args)
        {
            Console.WriteLine("Din poäng: " + score);
            AddScore();
            AnnanMetod();
            Console.WriteLine("Din poäng: " + score);

            // Metod-variabel
            int price = 150;
            Console.WriteLine("Priset är: " + price);
            price = AddPrice(price);
            Console.WriteLine("Priset är: " + price);

            // Block-variabel
            int i = 0;


            for (i = 0; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Värdet på i: " + i);

            for(int j = 0; j <= 10; j++)
            { 
                Console.WriteLine(j); 
            }
            // Fungerar inte
            // Console.WriteLine(j);

        }
        static void AddScore()
        {
            score = score + 125;
        }

        static int AddPrice(int price)
        {
            price = price + 199;
            return price;
        }

        static void AnnanMetod()
        {
            int scroc = 50;
            score = score + 90000;
            
        }
    }
}

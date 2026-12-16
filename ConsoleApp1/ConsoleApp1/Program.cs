namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");
        StartHere:
            Console.WriteLine("Kirjuta, kas ForLoop või WhileLoop");
            string choice = Console.ReadLine();
            if (choice == "ForLoop")
            {
                ForLoop();
            }
            else if (choice == "WhileLoop")
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Error, proovi uuesti");
                goto StartHere;
            }
        }
        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");
            }
        }

        static void WhileLoop()
        {
            int j = 0;
            while (j < 3)
            {
                Console.WriteLine("Tere tulemast while loop");
                j++;
            }
        }
    }
}

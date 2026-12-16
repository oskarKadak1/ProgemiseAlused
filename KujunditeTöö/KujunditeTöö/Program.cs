namespace KujunditeTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta number, et valida kujund");
            Console.WriteLine("1. Püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruut");
            Console.WriteLine("4. Trapets");

            String choice = Console.ReadLine();

            if (choice == "1")
            {
                Püramiid();
            }
            else if (choice == "2")
            {
                Ristkülik();
            }
            else if (choice == "3")
            {
                Ruut();
            }
            else if (choice == "4")
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("Sisestasite vale numbri");
            }
        }
        static void Püramiid()
        {
            Console.WriteLine("--------");
            Console.WriteLine("Püramiid");

            int i, j, a, b, c;
            Console.WriteLine("Sisesta külje pikkus");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta kõrgus");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta aluse pikkus");
            c = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= b; i++)
            {
                for (j = 1; j <= b - i; j++)
                    Console.Write(" ");

                for (j = 1; j <= 2 * i - 1; j++)
                    Console.Write("*");

                Console.Write("\n");
            }
            Console.WriteLine("-------");
            Console.WriteLine("Valemid");
            // P = a+b+c
            // S = A^2 + 2ah
            int ümbermõõt = a + b + c;
            Console.WriteLine($"Ümbermõõt on {ümbermõõt}");

            int täispindala = a * a + 2 * (a * b);
            Console.WriteLine($"Täispindala on {täispindala}");
        }
        static void Ristkülik()
        {

        }
        static void Ruut()
        {

        }
        static void Trapets()
        {

        }
    }
}

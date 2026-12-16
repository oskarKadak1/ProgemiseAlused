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
            int PüramiidÜmbermõõt = a + b + c;
            Console.WriteLine($"Ümbermõõt on {PüramiidÜmbermõõt}");

            int PüramiidTäispindala = a * a + 2 * (a * b);
            Console.WriteLine($"Täispindala on {PüramiidTäispindala}");
        }
        static void Ristkülik()
        {
            Console.WriteLine("---------");
            Console.WriteLine("Ristkülik");

            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud!");
            Console.WriteLine("Pikkus");
            double Ristkülikheight = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius");
            double Ristkülikwidth = double.Parse(Console.ReadLine());

            for (int row = 1; row <= Ristkülikheight; row++)
            {
                for (int column = 1; column <= Ristkülikwidth; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "* ";
                    }
                    else
                    {
                        mark = "* ";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
            Console.WriteLine("-------");
            Console.WriteLine("Valemid");
            // S = a * b
            // P = 2 * (a + b)

            double RistkülikPindala = Ristkülikheight * Ristkülikwidth;
            Console.WriteLine($"Ristküliku pindala on {RistkülikPindala}");

            double RistkülikÜmbermõõt = 2 * (Ristkülikheight + Ristkülikwidth);
            Console.WriteLine($"Ristküliku ümbermõõt on {RistkülikÜmbermõõt}");
        }
        static void Ruut()
        {
            Console.WriteLine("----");
            Console.WriteLine("Ruut");

            Console.WriteLine("Pikkus");
            double RuuduKülg = double.Parse(Console.ReadLine());
            Console.WriteLine("Laius");
            double width = RuuduKülg;

            for (int row = 1; row <= RuuduKülg; row++)
            {
                for (int column = 1; column <= width; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "* ";
                    }
                    else
                    {
                        mark = "* ";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }

            Console.WriteLine("Valemid");
            Console.WriteLine("-------");
            // S = a * a
            // P = 4 * a

            double RuuduPindala = RuuduKülg * RuuduKülg;
            Console.WriteLine($"Ruudu pindala on {RuuduPindala}");

            double RuuduÜmbermõõt = 4 * RuuduKülg;
            Console.WriteLine($"Ruudu ümbermõõt on {RuuduÜmbermõõt}");

        }
        static void Trapets()
        {
            Console.WriteLine("-------");
            Console.WriteLine("Trapetsi valemid");

            Console.WriteLine("Sisesta Kõrgus");
            double TrapetsKõrgus = double.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta alus 1");
            double TrapetsAlus1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta alus 2");
            double TrapetsAlus2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta külg 1");
            double TrapetsKülg1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta Külg 2");
            double TrapetsKülg2 = double.Parse(Console.ReadLine());

            // S = ((alus1 + alus2) * kõrgus)
            // P = a + b + c + d

            double TrapetsiPindala = (TrapetsAlus1 * TrapetsAlus2) * TrapetsKõrgus;
            Console.WriteLine($"Trapetsi pindala on {TrapetsiPindala}");

            double TrapetsiÜmbermõõt = TrapetsAlus1 + TrapetsAlus2 + TrapetsKülg1 + TrapetsKülg2;
            Console.WriteLine($"Trapetsi ümbermõõt on {TrapetsiÜmbermõõt}");
        }
    }
}

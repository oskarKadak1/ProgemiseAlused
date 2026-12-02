namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ring");

            double radius;
            double thickness = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be a positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - thickness, rOut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }

            double pindala = Math.PI * Math.Pow(radius, 2);
            double ümbermõõt = 2 * Math.PI * radius;

            Console.WriteLine("-----------------");
            Console.WriteLine("Pindala: ~" + Math.Round(pindala, 2));
            Console.WriteLine("Ümbermõõt: ~" + Math.Round(ümbermõõt, 2));
        }
    }
}

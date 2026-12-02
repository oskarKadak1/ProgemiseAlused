namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("---------------------------------");
            //vaja teha string array, H, e, l, l, o
            //kasuta for loopi iga tähe välja printimisel

            string[] array = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }
            Console.WriteLine("---------------------------------");
            //kasutage foreachi, et saada sama tulemus

            foreach (var item in array)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("---------------------------------");
        }
    }
}

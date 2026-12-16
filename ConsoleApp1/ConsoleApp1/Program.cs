namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

            //vaja teha meetod nimega ForLoop
            //meetodi sees tehakse for loopiga kolm korda Tere tulemast
            //Kasutaja saab valida if ja else kahe meetodi vahel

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

        //Meetod nimega WhileLoop ja kolm korda ütleb
        //, et Tere tulenast while loop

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

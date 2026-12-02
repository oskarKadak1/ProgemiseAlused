namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //>>>>>>>>>>>>>
            //Koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema,
            //Kellel on kõige pikem nimetus. Koosta programm, kus on antud loomanimede järjend.
            //Loo meetod, mis saab argumendina ette looma nime ja tagastab (mitte ei trüki!)
            //Selle pikkuse. Lase programmil kutsuda meetod välja
            //iga loomanimede järjendi elemendiga ja trükib ekraanile nime pikkuse.
            //Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime
            //(Võrdsete pikkuste puhul võib esitada vaid ühe pikimatest)

            //1. massiivi tegemine
            string[] animalName = { "Kass", "Jänes", "Sipelgasiil", "lendorav" };
            //2. Programm peab aru saama sõna pikkusest
            int longerName = animalName[0].Length;
            string longernameString = animalName[0];
            //3. for loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
            //for loopi sees tuleks kasutada if-i
            for (int i = 0; i < animalName[i].Length; i++)
            {
                if (longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    longernameString = animalName[i];
                }

                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLength);
                Console.WriteLine();
            }

            Console.WriteLine("Kõige pikem nimi oli {0} ja mille nime pikkus oli: {1}",
                longernameString, longerName);

        }

        //4. tee meetodi
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}

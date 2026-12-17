using System.ComponentModel;

namespace MethodCallCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Mari";
            int age = 18;
            Intro(name, age);
            // võimalik ka Intro("Mari", 18);

            //nüüd kutsume NameAge meetodi välja
            //kui kasutad andmetüübi meetotit, siis tuleb class
            //uuesti välja initsialiseerida 
            Program pro = new();
            pro.NameAge("Asd", 20);
            //Või
            // Console.WriteLine(pro.NameAge("Qwe", 23));

            //----------------------------------------------
            //nüüd tuleb teha andmemeetod Adding, mille sees on kaks muutujat nimega
            //nr1 ja nr2
            Console.WriteLine("Sisesta esimene number");
            int nr1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta teine number");
            int nr2 = int.Parse(Console.ReadLine());

            int sum = pro.Adding(nr1, nr2);
            Console.WriteLine("Kahe numbri liitmisel said: " + sum);

        }

        //tuleb kirjutada meetod nimega Intro, milles on parameetrid name ja age
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }

        public string NameAge(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";

            //kui on tegemist andmemeetoodiga ja antud juhul on see string,
            //siis ei saa tagastade age, mis on int andmetüüp
            //kui soovid age tagstada, siis meetod peab olema int
            //return age; <------ veateade
        }
        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}

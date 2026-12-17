using System.Text;
using System.Text.RegularExpressions;


namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, " +
                "kus - tähistab tundmatut tähte");

            string input = Console.ReadLine();
            //WordFinder meetod on vaja välja kutsuda
            //kui meetodil on parameeter, siis see eeldab välja kutsumisel ka parameetrit
            //milleks antud juhul on input
            //lisaks sellel ootab ka sama andmetüübina
            WordFinder(input);


        }

        private static void WordFinder(string choice)
        {
            //See loob regulaaravaldise, mis otsib teksti seest sõna choice väärtuse järgi, suur- ja väiketähti arvestamata.
            //choice.Replace("-", "\\w") asendab iga sidekriipsu regexi mustriga \w — see sobib ühe sõna märgiga(täht, number või alakriips).
            //\b lisab sõnapiiri mustri ette, et vaste algaks sõna piirilt.
            //RegexOptions.IgnoreCase eirab tähesuurust.
            //RegexOptions.Compiled kompileerib regexi korduvaks kasutamiseks.
            //Näiteks kui choice on abc - def, otsitakse mustrit \babc\wdef.
            //Märkus: \b on lisatud ainult ette, mitte lõppu. Samuti võib choice sisaldada muid regexi erimärke, mis muudavad mustrit; nende käsitlemiseks kasuta vajadusel Regex.Escape.
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                lineNumber++;
                                Console.WriteLine(lineNumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}

namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");
            FileWordReader();
            
        }
        static void FileWordReader()
        {
            string line;
            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int count = 0;
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();

                        count++;
                        //Length loeb tähemärkide arvu line muutujas
                        Console.WriteLine($"{count} {line} {line.Length}");
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}

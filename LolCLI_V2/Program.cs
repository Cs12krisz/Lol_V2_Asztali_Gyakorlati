
using LolCLI_V2.Models;

namespace LolCLI_V2
{
    public class Program
    {
        public static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Feladat1();
            Feladat2();
            Feladat3();
            Feladat5();

        }

        private static void Feladat5()
        {
            var legnagyobbHPHos = hosok.MaxBy(h => h.HpErtek(15));
            Console.WriteLine($"5. Feladat: 15. szinten a legnyagyobb HP-vel rendelkező hős {legnagyobbHPHos.Name}; HP={legnagyobbHPHos.HpErtek(15)}");
        }

        private static void Feladat3()
        {
            string nev;
            int index;
            do
            {
                Console.Write("3. Feladat: Kérem adja meg a hős nevét: ");
                nev = Console.ReadLine();
                index = hosok.IndexOf(hosok.FirstOrDefault(h => h.Name == nev));
            }
            while (index == -1);

            Console.WriteLine($"\t{hosok[index].Name} adatai: HP:{hosok[index].HP}; Kategória: {hosok[index].Category}");
        }

        private static void Feladat2()
        {
            Console.WriteLine($"2. Feladat: Az állományban {hosok.Count} hős található");
        }

        public static void Feladat1()
        {
            StreamReader streamReader = new StreamReader("champions2017_V2.txt");
            streamReader.ReadLine();
            while (!streamReader.EndOfStream)
            {
                Hos hos = new Hos(streamReader.ReadLine());
                hosok.Add(hos);
            }
            streamReader.Close();
        }
    }
}

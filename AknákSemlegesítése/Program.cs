namespace AknákSemlegesítése
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int oszlopok = 0;
            int sorok = 0;

            int lovesekSzama = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("Add meg a pálya oszlopainak számát: ");
                oszlopok = Convert.ToByte(Console.ReadLine());

            } while (oszlopok < 5 || oszlopok > 70);

            do
            {
                Console.Clear();
                Console.WriteLine($"Oszlopok száma: {oszlopok}");

                Console.WriteLine("Add meg a pálya sorainak számát: ");
                sorok = Convert.ToByte(Console.ReadLine());

            } while (sorok < 5 || sorok > 20);

            Console.Clear();

            Console.WriteLine($"Oszlopok száma: {oszlopok}");
            Console.WriteLine($"Sorok száma: {sorok}");

            int aknakFelsoHatara = (sorok * oszlopok) / 10;
            int aknaAlsoHatara = 1;

            int aknakSzama = 0;

            do
            {
                Console.Clear();
                Console.WriteLine($"Add meg hogy mennyi akna legyen: ({aknaAlsoHatara}-{aknakFelsoHatara}) ");
                aknakSzama = Convert.ToInt32(Console.ReadLine());

            } while (aknakSzama < aknaAlsoHatara || aknakSzama > aknakFelsoHatara);

            Console.Clear();

            Console.WriteLine($"Oszlopok száma: {oszlopok}");
            Console.WriteLine($"Sorok száma: {sorok}");
            Console.WriteLine($"Aknák száma: {aknakSzama}");

            int[,] terkep = TerkepLetrehozasa(sorok,oszlopok,aknakSzama);
            TerkepKirajzolasa(terkep);

            // KOORDINÁTA BEKÉRÉSE

            Console.Clear();

            bool kilep = false;
            int lovesOszlopa = 0;
            int lovesSora = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("Lövés oszlopa: ");

                string lovesOszlopaStr = Console.ReadLine().ToLower();

                if (lovesOszlopaStr == "exit")
                {
                    kilep = true;
                    break;
                }
                else if (lovesOszlopaStr == "map")
                {
                    TerkepKirajzolasa(terkep);
                    Console.WriteLine("Nyomj meg egy gombot a folytatáshoz...");
                    Console.ReadKey();
                }
                else
                {
                    lovesOszlopa = Convert.ToInt32(lovesOszlopaStr);
                }

            } while (lovesOszlopa < 1 || lovesOszlopa > oszlopok);

            do
            {
                Console.Clear();
                Console.WriteLine($"Lövés oszlopa: {lovesOszlopa}");
                Console.WriteLine("Lövés sora: ");

                string lovesSoraStr = Console.ReadLine().ToLower();

                if (lovesSoraStr == "exit")
                {
                    kilep = true;
                    break;
                }
                else if (lovesSoraStr == "map")
                {
                    TerkepKirajzolasa(terkep);
                    Console.WriteLine("Nyomj meg egy gombot a folytatáshoz...");
                    Console.ReadKey();
                }
                else
                {
                    lovesSora = Convert.ToInt32(lovesSoraStr);
                }

            } while (lovesSora < 1 || lovesSora > sorok);

            lovesekSzama++;

            Console.Clear();

            Console.WriteLine($"Lövés oszlopa: {lovesOszlopa}");
            Console.WriteLine($"Lövés sora: {lovesSora}");

            // LÖVÉS


        }

        static int[,] TerkepLetrehozasa(int sorok,int oszlopok,int aknakSzama)
        {
            int[,] terkep = new int[sorok, oszlopok];

            Random veletlen = new Random();

            int aktivAknak = 0;

            while (aktivAknak < aknakSzama)
            {
                int sor = veletlen.Next(sorok);
                int oszlop = veletlen.Next(oszlopok);

                if (terkep[sor, oszlop] == 0)
                {
                    terkep[sor, oszlop] = 1;
                    aktivAknak++;
                }
            }

            return terkep;
        }

        static void TerkepKirajzolasa(int[,] terkep)
        {
            int sorok = terkep.GetLength(0);
            int oszlopok = terkep.GetLength(1);

            Console.Write("  ");
            for (int oszlopIdx = 0; oszlopIdx < oszlopok; oszlopIdx++)
            {
                Console.Write($"{oszlopIdx + 1} ");
            }
            Console.WriteLine();

            for (int sorIdx = 0; sorIdx < sorok; sorIdx++)
            {
                Console.Write($"{sorIdx + 1} ");

                for (int oszlopIdx = 0; oszlopIdx < oszlopok; oszlopIdx++)
                {
                    int ertek = terkep[sorIdx, oszlopIdx];

                    if (ertek == 2)
                    {
                        Console.Write("X ");
                    }
                    else if (ertek == 3)
                    {
                        Console.Write("o ");
                    }
                    else
                    {
                        Console.Write(". ");
                    }
                }

                Console.WriteLine();
            }
        }
    }
}

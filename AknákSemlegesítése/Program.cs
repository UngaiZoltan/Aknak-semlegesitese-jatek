namespace AknákSemlegesítése
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok = 0;
            int sorok = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("Add meg a pálya oszlopainak számát: ");
                oszlopok = Convert.ToInt32(Console.ReadLine());

            } while (oszlopok < 5 || oszlopok > 70);

            do
            {
                Console.Clear();
                Console.WriteLine($"Oszlopok száma: {oszlopok}");

                Console.WriteLine("Add meg a pálya sorainak számát: ");
                sorok = Convert.ToInt32(Console.ReadLine());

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

            int[,] terkep = TerkepLetrehozasa(sorok, oszlopok, aknakSzama);

            int lovesekSzama = 0;
            int semlegesitettAknak = 0;
            bool kilep = false;
            string utolsoUzenet = "Kezdődik a semlegesítés!";

            while (semlegesitettAknak < aknakSzama && kilep == false)
            {
                int megmaradtAknak = aknakSzama - semlegesitettAknak;
                double hatekonysag = 0.0;

                if (lovesekSzama > 0)
                {
                    hatekonysag = 100.0 * semlegesitettAknak / lovesekSzama;
                }

                Console.Clear();
                Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {megmaradtAknak} | Hatékonyság: {hatekonysag:0.##}%");
                Console.WriteLine(utolsoUzenet);
                Console.WriteLine();

                int lovesOszlopa = 0;
                int lovesSora = 0;

                do
                {
                    Console.WriteLine("Lövés oszlopa (vagy 'map' / 'exit'): ");
                    string? beolvasottOszlop = Console.ReadLine();
                    string lovesOszlopaStr = "";

                    if (beolvasottOszlop != null)
                    {
                        lovesOszlopaStr = beolvasottOszlop.ToLower();
                    }

                    if (lovesOszlopaStr == "exit")
                    {
                        kilep = true;
                        break;
                    }
                    else if (lovesOszlopaStr == "map")
                    {
                        Console.Clear();
                        TerkepKirajzolasa(terkep);
                        Console.WriteLine();
                        Console.WriteLine("Nyomj meg egy gombot a folytatáshoz...");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {megmaradtAknak} | Hatékonyság: {hatekonysag:0.##}%");
                        Console.WriteLine(utolsoUzenet);
                        Console.WriteLine();
                    }
                    else
                    {
                        lovesOszlopa = Convert.ToInt32(lovesOszlopaStr);
                    }

                } while (lovesOszlopa < 1 || lovesOszlopa > oszlopok);

                if (kilep == false)
                {
                    do
                    {
                        Console.WriteLine("Lövés sora (vagy 'map' / 'exit'): ");
                        string? beolvasottSor = Console.ReadLine();
                        string lovesSoraStr = "";

                        if (beolvasottSor != null)
                        {
                            lovesSoraStr = beolvasottSor.ToLower();
                        }

                        if (lovesSoraStr == "exit")
                        {
                            kilep = true;
                            break;
                        }
                        else if (lovesSoraStr == "map")
                        {
                            Console.Clear();
                            TerkepKirajzolasa(terkep);
                            Console.WriteLine();
                            Console.WriteLine("Nyomj meg egy gombot a folytatáshoz...");
                            Console.ReadKey();
                            Console.Clear();
                            Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {megmaradtAknak} | Hatékonyság: {hatekonysag:0.##}%");
                            Console.WriteLine(utolsoUzenet);
                            Console.WriteLine($"Lövés oszlopa: {lovesOszlopa}");
                            Console.WriteLine();
                        }
                        else
                        {
                            lovesSora = Convert.ToInt32(lovesSoraStr);
                        }

                    } while (lovesSora < 1 || lovesSora > sorok);
                }

                if (kilep == false)
                {
                    lovesekSzama++;

                    int sorIndex = lovesSora - 1;
                    int oszlopIndex = lovesOszlopa - 1;
                    int mezoErtek = terkep[sorIndex, oszlopIndex];

                    if (mezoErtek == 1)
                    {
                        terkep[sorIndex, oszlopIndex] = 2;
                        semlegesitettAknak++;
                        utolsoUzenet = $"TALÁLAT! Akna semlegesítve ({lovesOszlopa}. oszlop, {lovesSora}. sor).";
                    }
                    else if (mezoErtek == 2)
                    {
                        utolsoUzenet = $"Ide már lőttél ({lovesOszlopa}. oszlop, {lovesSora}. sor) — ez az akna már semlegesítve van.";
                    }
                    else if (mezoErtek == 3)
                    {
                        utolsoUzenet = $"Ide már lőttél ({lovesOszlopa}. oszlop, {lovesSora}. sor) — üres mező volt.";
                    }
                    else
                    {
                        terkep[sorIndex, oszlopIndex] = 3;
                        string muszerJelzes = KeresoMuszer(terkep, sorIndex, oszlopIndex);
                        utolsoUzenet = $"Mellé! Üres mező ({lovesOszlopa}. oszlop, {lovesSora}. sor). {muszerJelzes}";
                    }
                }
            }

            int vegsoMegmaradtAknak = aknakSzama - semlegesitettAknak;
            double vegsoHatekonysag = 0.0;

            if (lovesekSzama > 0)
            {
                vegsoHatekonysag = 100.0 * semlegesitettAknak / lovesekSzama;
            }

            Console.Clear();
            Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {vegsoMegmaradtAknak} | Hatékonyság: {vegsoHatekonysag:0.##}%");
            Console.WriteLine();
            TerkepKirajzolasa(terkep);
            Console.WriteLine();

            if (semlegesitettAknak == aknakSzama)
            {
                Console.WriteLine("Gratulálok! Minden aknát sikeresen semlegesítettél!");
            }
            else
            {
                Console.WriteLine("Kiléptél a játékból.");
            }
        }

        static int[,] TerkepLetrehozasa(int sorok, int oszlopok, int aknakSzama)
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

        static string KeresoMuszer(int[,] terkep, int sorIndex, int oszlopIndex)
        {
            int sorok = terkep.GetLength(0);
            int oszlopok = terkep.GetLength(1);
            string talalatok = "";

            for (int dSor = -1; dSor <= 1; dSor++)
            {
                for (int dOszlop = -1; dOszlop <= 1; dOszlop++)
                {
                    if (dSor == 0 && dOszlop == 0)
                    {
                        continue;
                    }

                    int szomszedSor = sorIndex + dSor;
                    int szomszedOszlop = oszlopIndex + dOszlop;

                    if (szomszedSor >= 0 && szomszedSor < sorok && szomszedOszlop >= 0 && szomszedOszlop < oszlopok)
                    {
                        if (terkep[szomszedSor, szomszedOszlop] == 1)
                        {
                            string irany = IranyNev(dSor, dOszlop);
                            if (talalatok != "")
                            {
                                talalatok = talalatok + ", ";
                            }
                            talalatok = talalatok + irany;
                        }
                    }
                }
            }

            if (talalatok == "")
            {
                return "A vizsgált mezőkön nincs akna.";
            }

            return "Keresőműszer - aktív akna itt: " + talalatok + ".";
        }

        static string IranyNev(int dSor, int dOszlop)
        {
            if (dSor == -1 && dOszlop == 0)
            {
                return "észak (fel)";
            }
            if (dSor == 1 && dOszlop == 0)
            {
                return "dél (le)";
            }
            if (dSor == 0 && dOszlop == 1)
            {
                return "kelet (jobbra)";
            }
            if (dSor == 0 && dOszlop == -1)
            {
                return "nyugat (balra)";
            }
            if (dSor == -1 && dOszlop == 1)
            {
                return "északkelet (jobb fel)";
            }
            if (dSor == -1 && dOszlop == -1)
            {
                return "északnyugat (bal fel)";
            }
            if (dSor == 1 && dOszlop == 1)
            {
                return "délkelet (jobb le)";
            }

            return "délnyugat (bal le)";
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
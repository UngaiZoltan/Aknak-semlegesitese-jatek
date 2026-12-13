namespace AknákSemlegesítése
{
    internal class Program
    {
        static void Main(string[] args)
        {

            byte oszlopok = 0;
            byte sorok = 0;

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
        }
    }
}

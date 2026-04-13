namespace GLS_CLI
{
    public class Program
    {

        public static List<AutoAdatok> lista = new List<AutoAdatok>();

        static void Main(string[] args)
        {

            Beolvas();

            NapAdatokSzama();

            SoforokSzama();

            HaviOsszesKilometer();

            AtlagosNapiFogyasztas();

            LegtobbetVezetettSofor();

        }

        public static void Beolvas()
        {

            StreamReader sr = new StreamReader("GLS.txt");

            while (!sr.EndOfStream)
            {

                lista.Add( new AutoAdatok( sr.ReadLine()));

            }

            sr.Close();
        }

        static void NapAdatokSzama()
        {

            Console.WriteLine("2. Feladat:");

            Console.WriteLine($"\tAz autó használatban töltött napjainak száma:{lista.Count()}");

        }

        static void SoforokSzama()
        {

            Console.WriteLine("3. Feladat:");

            Console.WriteLine($"\tKülönböző sofőrök száma: {lista.Select(x => x.SoforTeljesNeve).Distinct().Count()}");

        }

        static void HaviOsszesKilometer()
        {

            Console.WriteLine("4. Feladat:");

            Console.WriteLine($"\tAz összes megtett kilométer:{lista.Select(x => x.NapiKilometer).Sum()} km");

        }

        public static double AtlagosNapiFogyasztasKiszamitas(double fogyasztasLiter, double megtettKilometer)
        {

            if (fogyasztasLiter <= 0 || megtettKilometer <= 0)
            {

                return 0;

            }
            else
            {

                return fogyasztasLiter / (megtettKilometer / 100);

            }
        }

        static void AtlagosNapiFogyasztas()
        {

            Console.WriteLine("6. Feladat:");

            double osszFogyasztas = lista.Sum(x => x.NapiFogyasztas);

            double osszKm = lista.Sum(x => x.NapiKilometer);

            double atlag = AtlagosNapiFogyasztasKiszamitas(osszFogyasztas, osszKm);

            Console.WriteLine($"Átlagos fogyasztás: {atlag} liter/100 km");

        }

        static void LegtobbetVezetettSofor()
        {

            Console.WriteLine("7. Feladat:");

            Console.WriteLine($"A legtöbbet vezető sofőr: {lista.GroupBy(x => x.SoforTeljesNeve).OrderByDescending(g => g.Count()).First().Key}, napok száma: {lista.GroupBy(x => x.SoforTeljesNeve).OrderByDescending(g => g.Count()).First().Count()}");

        }
    }
}

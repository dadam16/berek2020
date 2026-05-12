namespace bérek2020
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Alkalmazott> alkalmazottak = new List<Alkalmazott>();

			string[] sorok = File.ReadAllLines("berek2020.txt");

			for (int i = 1; i < sorok.Length; i++)
			{
				string[] adatok = sorok[i].Split(';');

				alkalmazottak.Add(new Alkalmazott(
					adatok[0],
					adatok[1],
					adatok[2],
					int.Parse(adatok[3]),
					int.Parse(adatok[4])
				));
			}

			Console.WriteLine("Feladat 3");
            Console.WriteLine($"Dolgozók száma: {alkalmazottak.Count()} fő");

			Console.WriteLine("Feladat 4");
			double atlagber = alkalmazottak.Average(a => a.Ber) / 1000.0;
			Console.WriteLine($"Bérek átlaga: {atlagber:F1} eFt");

			Console.WriteLine("Feladat 5");
            Console.Write("Kérem egy részleg nevét: ");
			string reszlegNev = Console.ReadLine();
			
			Console.WriteLine("Feladat 6");

			List<Alkalmazott> reszlegAlkalmazottak = alkalmazottak.Where(a => a.Reszleg == reszlegNev).ToList();

			if (reszlegAlkalmazottak.Count == 0)
			{
				Console.WriteLine("A megadott részleg nem létezik a cégnél!");
			}
			else
			{
				Alkalmazott legdraggabb = reszlegAlkalmazottak.OrderByDescending(x => x.Ber).First();
				Console.WriteLine("A legtöbbet kereső dolgozó a megadott részlegen");
				Console.WriteLine($"Név: {legdraggabb.Nev}");
				Console.WriteLine($"Neme: {legdraggabb.Neme}");
				Console.WriteLine($"Belépés: {legdraggabb.BelepesiEv}");
				Console.WriteLine($"Bér: {legdraggabb.Ber:N0} Forint");
			}

            







		} 
    }
}


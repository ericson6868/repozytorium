using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace ProjektMieszkania
{
	class Mieszkanie
	{
		public string adres;
		public int liczbaPokoi;
		public int cena;
		public Mieszkanie(string adres, int liczbaPokoi, int cena)
		{
			this.adres = adres;
			this.liczbaPokoi = liczbaPokoi;
			this.cena = cena;
		}
	}
	class Program
	{
		static void Main(string[] args)
		{
			List<Mieszkanie> mieszkania = new List<Mieszkanie>();
			string plik = "mieszkania.json";
			if (File.Exists(plik))
			{
				string json = File.ReadAllText(plik);
				mieszkania = JsonSerializer.Deserialize<List<Mieszkanie>>(json, new JsonSerializerOptions { IncludeFields = true }) ?? new List<Mieszkanie>();
			}
			Console.Write("Podaj adres mieszkania: ");
			string adres = Console.ReadLine();
			Console.Write("Podaj liczbe pokoi: ");
			int.TryParse(Console.ReadLine(), out int liczbaPokoi);
			Console.Write("Podaj cene mieszkania: ");
			int.TryParse(Console.ReadLine(), out int cena);
			mieszkania.Add(new Mieszkanie(adres, liczbaPokoi, cena));
			Console.WriteLine("\nLista mieszkan:");
			foreach (Mieszkanie m in mieszkania)
			{
				Console.WriteLine(m.adres + " - " + m.liczbaPokoi + " pokoi - " + m.cena + " zl");
			}
			string jsonZapis = JsonSerializer.Serialize(mieszkania, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true });
			File.WriteAllText(plik, jsonZapis);
			Console.WriteLine("\nZapisano do JSON!");
			Console.ReadKey();
		}
	}
}

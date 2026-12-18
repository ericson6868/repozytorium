
using System;
class Program
{
	static void Main()
	{
		Console.Write("Podaj liczbe poziomow (3-15):");
		int poziomy = int.Parse(Console.ReadLine());
		if(poziomy < 3 || poziomy > 15)
		{
			Console.WriteLine("Nieprawidlowa liczba poziomow");
			return;
		}
		Console.Write("Podaj liczbe ozdob:");
		int ozdoby = int.Parse(Console.ReadLine());
		Console.Write("Podaj liczbe prezentow:");
		int prezenty = int.Parse(Console.ReadLine());
		int licznik = 0;
		string znaki = "@*#";
		Console.WriteLine("    *");
		for(int i = 1; i <= poziomy; i++)
		{
			Console.Write(new string(' ', poziomy - i));
			Console.Write("/");
			for(int j = 0; j < i * 2 - 1; j++)
			{
				if(licznik < ozdoby && j % 2 == 0)
				{
					Console.Write(znaki[licznik % 3]);
					licznik++;
				}
				else
				{
					Console.Write("-");
				}
			}
			Console.WriteLine("\\");
			Console.Write(new string(' ', poziomy - i));
			Console.Write("/");
			Console.WriteLine(new string('_', i * 2 - 1) + "\\");
		}
		int pien = 2;
		if(poziomy >= 6 && poziomy <= 9)
			pien = 3;
		if(poziomy >= 10)
			pien = 4;
		for(int i = 0; i < pien; i++)
		{
			Console.WriteLine(new string(' ', poziomy) + "| |");
		}
		for(int i = 0; i < prezenty; i++)
		{
			Console.Write("[#] ");
		}
	}
}

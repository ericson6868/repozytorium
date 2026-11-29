using System;
class Auto
{
    public double cena;
    public string model;
    public string marka;
    public int przebieg;
    public int rocznik;
    public void Prowadz()
    {
        Console.WriteLine("Samochod jedzie");
    }
    public void Zatrzymaj()
    {
        Console.WriteLine("Samochod zatrzymany");
    }
    public void Opisz()
    {
        Console.WriteLine("Marka: " + marka);
        Console.WriteLine("Model: " + model);
        Console.WriteLine("Cena: " + cena + " zl");
        Console.WriteLine("Przebieg: " + przebieg + " km");
        Console.WriteLine("Rocznik: " + rocznik);
    }
    public void Promocja()
    {
        cena = cena * 0.9;
        Console.WriteLine("Nowa cena po promocji: " + cena + " zl");
    }
}
class Program
{
    static Auto DodajAuto()
    {
        Auto a = new Auto();
        Console.Write("Podaj marke: ");
        a.marka = Console.ReadLine();
        Console.Write("Podaj model: ");
        a.model = Console.ReadLine();
        Console.Write("Podaj cene: ");
        a.cena = double.Parse(Console.ReadLine());
        Console.Write("Podaj przebieg: ");
        a.przebieg = int.Parse(Console.ReadLine());
        Console.Write("Podaj rocznik: ");
        a.rocznik = int.Parse(Console.ReadLine());
        return a;
    }
    static void Main()
    {
        Auto auto = new Auto();
        int wybor;
        do
        {
            Console.WriteLine("\n--- SALON SAMOCHODOWY ---");
            Console.WriteLine("1. Dodaj samochod");
            Console.WriteLine("2. Opisz samochod");
            Console.WriteLine("3. Prowadz");
            Console.WriteLine("4. Zatrzymaj");
            Console.WriteLine("5. Promocja");
            Console.WriteLine("0. Wyjscie");
            Console.Write("Wybierz: ");
            wybor = int.Parse(Console.ReadLine());
            switch (wybor)
            {
                case 1:
                    auto = DodajAuto();
                    break;
                case 2:
                    auto.Opisz();
                    break;
                case 3:
                    auto.Prowadz();
                    break;
                case 4:
                    auto.Zatrzymaj();
                    break;
                case 5:
                    auto.Promocja();
                    break;
                case 0:
                    Console.WriteLine("Koniec programu.");
                    break;
                default:
                    Console.WriteLine("Nie ma takiej opcji!");
                    break;
            }
        } while (wybor != 0);
    }
}
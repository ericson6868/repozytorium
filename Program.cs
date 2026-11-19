Console.WriteLine("Wybierz 1-silnia lub 2-5 do obliczenia pola danej figury:");
double prostokat(double a, double b) => a * b;
double kwadrat(double a) => a * a;
double trojkat(double a, double h) => a * h / 2;
double kolo(double r) => 3.14 * r * r;
int silnia(int n)
{
    int w = 1;
    for (int i = 1; i <= n; i++)
    w *= i;
    return w;
}
int wybor;
do
{
    Console.WriteLine("\n1.silnia 2.prostokat 3.kwadrat 4.trojkat 5.kolo 0.koniec");
    if (!int.TryParse(Console.ReadLine(), out wybor))
    {
        Console.WriteLine("blad!");
        continue;
    }
    double a, b;
    switch (wybor)
    {
        case 1:
            Console.Write("Wybrales silnie podaj liczbe:");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine(silnia(n));
            break;
        case 2:
            Console.WriteLine("Wybrales prostokat wybierz 2 liczby:");
            a = double.Parse(Console.ReadLine());
            b = double.Parse(Console.ReadLine());
            Console.WriteLine(prostokat(a, b));
            break;
        case 3:
            Console.WriteLine("Wybrales kwadrat wybierz liczbe:");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine(kwadrat(a));
            break;

        case 4:
            Console.WriteLine("Wybrales trojkat wybierz dwie liczby:");
            a = double.Parse(Console.ReadLine());
            b = double.Parse(Console.ReadLine());
            Console.WriteLine(trojkat(a, b));
            break;
        case 5:
            Console.WriteLine("Wybrales kolo wybierz liczbe:");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine(kolo(a));
            break;
    }
} while (wybor != 0);

    
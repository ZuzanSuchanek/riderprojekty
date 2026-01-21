
Console.WriteLine("Zadejte prvni cislo:");
int number1 = int.Parse(Console.ReadLine());

Console.WriteLine("Zadejte operator (+, -, *, /):");
string op = Console.ReadLine();

Console.WriteLine("Zadejte druhe cislo:");
int number2 = int.Parse(Console.ReadLine());


float finalVysledek = Vypocitej(number1, number2, op);

Console.WriteLine("Vysledek je: " + finalVysledek);

float Vypocitej(int a, int b, string operace)
{
    float vysledek = 0;

    if (operace == "+")
    {
        return a + b;
    }
    else if (operace == "-")
    {
        return a - b;
    }
    else if (operace == "*")
    {
        return a * b;
    }
    else if (operace == "/")
    {
        if (b == 0)
        {
            Console.WriteLine("Nulou delit nelze!");
            return 0;
        }
        return a / b;
    }
    else
    {
        Console.WriteLine("Neplatny operator!");
        return 0;
    }
}
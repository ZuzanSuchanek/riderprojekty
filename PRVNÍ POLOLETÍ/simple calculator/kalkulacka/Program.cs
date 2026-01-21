Console.WriteLine("zadejte prvni cislo");
string number = Console.ReadLine();
Console.WriteLine("zadejte operator");
string op = Console.ReadLine();
Console.WriteLine("zadejte druhe cislo");
string cislo2 = Console.ReadLine();

int number1 = int.Parse(number);
int cislo22 = int.Parse(cislo2);

switch (op)
{
    case "+":
    {
        float vysledek = number1 + cislo22;
        Console.Write(vysledek);
        break;
    }
    case "-":
    {
        float vysledek = number1 - cislo22;
        Console.Write(vysledek);
        break;
    }
    case "*":
    {
        float vysledek = number1 * cislo22;
        Console.Write(vysledek);
        break;
    }
    case "/":
    {
        if (cislo22 == 0)
        {
            Console.WriteLine("Nulou dělit nelze!");
        }
        else
        {
            float vysledek = number1 / cislo22;
            Console.WriteLine(vysledek);
        }
        break;
}
}
    
    

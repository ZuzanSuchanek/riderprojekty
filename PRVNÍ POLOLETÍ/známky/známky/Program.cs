Console.WriteLine("Zadejte známku (1-5):");
string vstup = Console.ReadLine();
int znamka = int.Parse(vstup);

switch (znamka)
{
    case 1:
        Console.WriteLine("Výborně");
        break;
    case 2:
        Console.WriteLine("Chvalitebně");
        break;
    case 3:
        Console.WriteLine("Dobře");
        break;
    case 4:
        Console.WriteLine("Dostatečně");
        break;
    case 5:
        Console.WriteLine("Nedostatečně");
        break;
    default:
        Console.WriteLine("Neplatná známka");
        break;
}
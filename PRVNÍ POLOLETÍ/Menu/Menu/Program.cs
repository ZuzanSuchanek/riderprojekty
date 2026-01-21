
Console.WriteLine("**************************");
Console.WriteLine("   Vyber si z menu:      *");
Console.WriteLine("1. Vklad na účet         *");
Console.WriteLine("2. Výběr z účtu          *");
Console.WriteLine("3. Zobrazení zůstatku    *");
Console.WriteLine("**************************");

string vstup = Console.ReadLine();

int volba = int.Parse(vstup);

switch (volba)
{
    case 1:
        Console.WriteLine("Budete vkládat na účet");
        break;
    case 2:
        Console.WriteLine("Budete vybírat z účtu");
        break;
    case 3:
        Console.WriteLine("Zobrazíme zůstatek");
        break;
    default:
        Console.WriteLine("Tato možnost neexistuje");
        break;
}
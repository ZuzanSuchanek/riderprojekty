string heslo = "pes";

Console.WriteLine("Zadejte heslo:");
string zadaneHeslo = Console.ReadLine();

if (zadaneHeslo == heslo)
{
    Console.WriteLine("Přihlášení proběhlo úspěšně!");
}
else
{
    Console.WriteLine("Špatné heslo, přístup zamítnut.");
}
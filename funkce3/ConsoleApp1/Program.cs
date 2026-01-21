string OhranicRameckem(string slovo)
{
    int delkaSlova = slovo.Length;
    string hvezdy = new string('*', delkaSlova + 2);
    string prostredniRadek = "*" + slovo + "*";
    string vysledek = $"{hvezdy}\n{prostredniRadek}\n{hvezdy}";
    return vysledek;
}

Console.WriteLine("Zadejte slovo:");
string input = Console.ReadLine();

Console.WriteLine(OhranicRameckem(input));
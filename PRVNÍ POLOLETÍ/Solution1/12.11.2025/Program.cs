Console.WriteLine("Zadejte své jméno a příjmění prosím.");
string jmeno = Console.ReadLine();

Console.WriteLine(jmeno.Trim());

int pocetZnaku = jmeno.Length;
Console.WriteLine($"Počet znaků: {pocetZnaku}");

Console.WriteLine(jmeno.ToUpper());

Console.WriteLine(jmeno.Contains("Jan"));

Console.WriteLine(jmeno[0] + " " + jmeno[jmeno.Length-1]);


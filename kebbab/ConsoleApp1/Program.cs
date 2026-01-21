/*
Console.WriteLine("napis jmeno a prijmeni");
string jmeno = Console.ReadLine();
Console.WriteLine(jmeno.Trim());
string[] jmeno1 = jmeno.Split(" ");
string nahoru = jmeno.ToUpper();
string nahoru2 = jmeno1[1].ToUpper();
string dolu = jmeno1[1].ToLower();
string dolu2 = dolu.Substring(1);

Console.WriteLine(nahoru[0] + "." + nahoru2[0] + dolu2);

string karel = "JMENO=Karel;VEK=45;MESTO=Praha";
string[] casti = karel.Split(';');
string jme = casti[0].Split('=')[1];
string vek = casti[1].Split('=')[1];
string mesto = casti[2].Split('=')[1];
Console.WriteLine($"{jme} {vek} {mesto}");



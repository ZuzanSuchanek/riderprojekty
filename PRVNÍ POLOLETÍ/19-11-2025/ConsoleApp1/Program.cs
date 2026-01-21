string path = "zaci.txt";

int celkovyvek = 0;
int pocetzaku = 0;

// Podmínka pro kontrolu existence souboru
if (File.Exists("zaci.txt"))
{
    //přečíst ten soubor po řádcích
    StreamReader sr = new StreamReader(path);
    
    string Line = sr.ReadLine();
    
    //while
    while (Line != null)
    {
        //logika pro zpracování tohoo řádku = práce s stringem
        Console.WriteLine(Line);
        string[] casti = Line.Split(';');
        Console.WriteLine($"{casti[0]}  {casti[1]} - Věk je {casti[2]}");
        int vek = int.Parse(casti[2]);
        celkovyvek += vek;
        pocetzaku ++;
    }
    sr.Close();
    
    double prumer = celkovyvek / (double)pocetzaku;
    Console.WriteLine($"prumer je {prumer}");
    
    StreamWriter sw = new StreamWriter("zaci.txt");
    sw.WriteLine($" celkovy počet zaku {pocetzaku}");
    sw.WriteLine($" celkovy vek {celkovyvek}");
    sw.WriteLine($" prumer vek {prumer}");
    
    sw.Close();
    
    //výpočet průměru počet řáku a celkový věk
}
// Jinak vypíšu chybu že soubrou neexistuje
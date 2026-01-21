Console.WriteLine("stisknete jedna pro zapnutini");
Console.WriteLine("stisknete dva pro nastaveni");
Console.WriteLine("stisknete tri pro exit");
string pes = Console.ReadLine();

while (true)
{
    if (pes == "1") ;
    {
        Console.WriteLine("nachazite se ve hre");
        break;
    }
    else if (pes == "2") ;
    {
        Console.WriteLine("jste v nastaveni");
        break;
    }
    else if (pes == "3") ;
    {
        Console.WriteLine(ukonceni program);
        break;
    }
}
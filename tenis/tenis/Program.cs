int bodyA = 0;
int bodyB = 0;
int gemyA = 0;
int gemyB = 0;
int setyA = 0;
int setyB = 0;

while (setyA < 2 && setyB < 2)
{
    Console.Clear();
    
    /////////////////////////// BODY ///////////////////////////
    
    string bodA;
    if (bodyA == 0)
    {
        bodA = "0";
    }
    else if (bodyA == 1)
    {
        bodA = "15";
    }
    else if (bodyA == 2)
    {
        bodA = "30";
    }
    else
    {
        bodA = "40";
    }

    string bodB;
    if (bodyB == 0)
    {
        bodB = "0";
    }
    else if (bodyB == 1)
    {
        bodB = "15";
    }
    else if (bodyB == 2)
    {
        bodB = "30";
    }
    else
    {
        bodB = "40";
    }
    
    /////////////////////////// TABULKA ///////////////////////////
    
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════╗");
    Console.WriteLine("║         TENISOVÝ ZÁPAS           ║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine("║                                  ║");
    Console.WriteLine("║   SETY: " + setyA + " - " + setyB + "                    ║");
    Console.WriteLine("║   GEMY: " + gemyA + " - " + gemyB + "                    ║");
    Console.WriteLine("║   BODY: " + bodA + " - " + bodB + "                    ║");
    Console.WriteLine("║                                  ║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine("║    KDO ZÍSKAL BOD? (1 nebo 2)    ║");
    Console.WriteLine("╚══════════════════════════════════╝");
    Console.Write("» » ");
    string vstup = Console.ReadLine();
    
    /////////////////////////// VSTUP A OŠETŘENÍ ///////////////////////////
    
    if (vstup == "1")
    {
        bodyA++;
    }
    else if (vstup == "2")
    {
        bodyB++;
    }
    else
    {
        Console.WriteLine("Zadej číslo 1 nebo 2.");
        Console.ReadKey();
        continue;
    }
    
    /////////////////////////// POČÍTÁNÍ BODŮ  ///////////////////////////
    
    if (bodyA >= 4)
    {
        gemyA++;
        bodyA = 0;
        bodyB = 0;
        Console.WriteLine("Hráč 1 vyhrál game.");
        Console.ReadKey();
    }
    else if (bodyB >= 4)
    {
        gemyB++;
        bodyA = 0;
        bodyB = 0;
        Console.WriteLine("Hráč 2 vyhrál game.");
        Console.ReadKey();
    }
    
    /////////////////////////// POČÍTÁNÍ GAME  ///////////////////////////
    
    if (gemyA >= 6)
    {
        setyA++;
        gemyA = 0;
        gemyB = 0;
        Console.WriteLine("Hráč 1 vyhrál set.");
        Console.ReadKey();
    }
    else if (gemyB >= 6)
    {
        setyB++;
        gemyA = 0;
        gemyB = 0;
        Console.WriteLine("Hráč 2 vyhrál set.");
        Console.ReadKey();
    }
}

/////////////////////////// SETY A KONEC HRY  ///////////////////////////

Console.Clear();
if (setyA == 2)
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("║    ************************************************    ║");
    Console.WriteLine("║    *                                               *   ║");
    Console.WriteLine("║    *                 G A M E   O V E R             *   ║");
    Console.WriteLine("║    *                                               *   ║");
    Console.WriteLine("║    ************************************************    ║");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("║          ░░░░░░░░░░░░ Hráč 1 vyhrál hru! ░░░░░░░░░░    ║");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════╝");
}
else
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("║    ************************************************    ║");
    Console.WriteLine("║    *                                               *   ║");
    Console.WriteLine("║    *                 G A M E   O V E R             *   ║");
    Console.WriteLine("║    *                                               *   ║");
    Console.WriteLine("║    ************************************************    ║");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("║          ░░░░░░░░░░░░ Hráč 2 vyhrál hru! ░░░░░░░░░░    ║");
    Console.WriteLine("║                                                        ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════╝");
}
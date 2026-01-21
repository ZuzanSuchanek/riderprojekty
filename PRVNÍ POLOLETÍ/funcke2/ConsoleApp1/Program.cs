
bool HesloKontrola(string heslo)
{
      bool MocKratke = heslo.Length < 8;
      bool ObsahujeSlovo = heslo.ToLower().Contains("heslo");

      return MocKratke || ObsahujeSlovo;
}

Console.WriteLine("zadejte heslo pro kontrolu");
string input = Console.ReadLine();

if (HesloKontrola(input))
{
      Console.WriteLine("NEBEZPEČNÉ");
}
else
{
      Console.WriteLine("BEZPEČNÉ");
}
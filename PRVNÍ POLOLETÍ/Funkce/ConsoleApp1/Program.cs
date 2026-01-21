void greet(string name)
{
    Console.WriteLine($"ahoj {name}!");
}

int AddTwoNumbers(int a, int b)
{
    return a + b;
}

void MakeDouble(int x)
{
    return x * 2;
}
greet("Jakub");
int u = AddTwoNumbers(3 , 4);
Console.WriteLine(u);

int u = MakeDouble(u);
Console.WriteLine(u);
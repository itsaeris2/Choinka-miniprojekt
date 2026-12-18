string[] znaki = { "*", "#", "@", "%" };Random random = new Random();
Console.WriteLine("Podaj ile choinka ma mieć pięter min 3 max 15)");if (!int.TryParse(Console.ReadLine(), out int pietra) || pietra < 3 || pietra > 15)

{

    Console.WriteLine("Choinka jest za duża albo zbyt mała");

    return;

}

int pien = 2;
if (pietra <= 5)
{
    pien = 0;

}else if (pietra <= 9)
{
    pien = 1;
}
else
{
    pien = 2;
}
    int poczatek = pietra + 8;
int spacja = poczatek;
int width = 1;
for (int i = 0; i < poczatek + 1; i++)

{
    Console.Write(" ");

}
Console.WriteLine("*");

for (int i = 0; i < pietra; i++)
{
    for (int j = 0; j < spacja; j++)
    {
        Console.Write(" ");
    }
    Console.Write("/");
    for (int j = 0; j < width; j++)
    {
        if (j % 2 == 1)
        {
            Console.Write(znaki[random.Next(znaki.Length)]);
        }
        else
        {
            Console.Write(" ");
        }

    }

    Console.WriteLine("\\");
    spacja--;
    width += 2;
    for (int j = 0; j < spacja; j++)
    {
        Console.Write(" ");
    }
    Console.Write("/");
    for (int j = 0; j < width; j++)
    {
        Console.Write("_");
    }
    Console.WriteLine("\\");
}
for (int i = 0; i < pien +1; i++)
{
    for (int j = 0; j < poczatek; j++)
    {
        Console.Write(" ");
    }
    Console.WriteLine("| |");
}

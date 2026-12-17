string[] znaki = { "*", "#", "@", "%" };
Random random = new Random();

Console.WriteLine("Podaj ile choinka ma mieć pięter min 3 max 15)");
if (!int.TryParse(Console.ReadLine(), out int pietra) || pietra < 3 || pietra > 15)
{
    Console.WriteLine("Choinka jest za duża albo zbyt mała");
    return;
}

int pien = 0;
if (pietra <= 5)
{
    pien = 2;
}
else if (pietra <= 9)
{
    pien = 3;
}

int poczatek = pietra + 8;
int spacja = poczatek;
int width = 1;

Console.WriteLine("Ile prezentów ma być? max 4");
if (!int.TryParse(Console.ReadLine(), out int prezenty) || prezenty < 0 || prezenty > 4)
{
    Console.WriteLine("Podaj ponownie ilość prezentów");
    return;
}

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

for (int i = 0; i < pien - 1; i++)
{
    for (int j = 0; j < poczatek; j++)
    {
        Console.Write(" ");
    }
    Console.WriteLine("| |");
}

int lewe = prezenty / 2 + prezenty % 2;
int prawe = prezenty / 2;

for (int j = 0; j < poczatek - lewe * 4; j++)
{
    Console.Write(" ");
}
for (int j = 0; j < lewe; j++)
{
    Console.Write("[" + znaki[random.Next(znaki.Length)] + "] ");
}
Console.Write("|_|");
for (int j = 0; j < prawe; j++)
{
    Console.Write(" [" + znaki[random.Next(znaki.Length)] + "]");
}
Console.WriteLine();

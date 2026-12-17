string[] znaki = { "*", "#" , "@", "%"};
Random random = new Random();
Console.WriteLine("Podaj ile choinka ma mieć pięter ");
/* dziala max 3 */
if (!int.TryParse(Console.ReadLine(), out int pietra))
{
    Console.WriteLine("Podaj liczbe całkowitą i max 3");
    return;
}
int pien = 0;
if (pietra == 3 || pietra == 4 || pietra == 5)
{
    pien++;
}
else if (pietra == 6 || pietra == 7 || pietra == 8 || pietra == 9)
{
    pien += 2;
}
else if (pietra == 10 || pietra == 11 || pietra == 12 || pietra == 13 || pietra == 14 || pietra == 15)
{
    pien += 3;
}
else
{
    Console.WriteLine("Choinka jest za duża albo zbyt mała");
    Environment.Exit(1);
}
int spacja = pietra + 4;
int width = 0;

/* uzyje komentarzy by nie zapomniec roznych sekcji co robia
 
 
 
 */
/* Jest to for ktory robi spacje dla gwiazdki*/
for (int i = 0; i < 7; i++)
{
    Console.Write(" ");
}

Console.WriteLine("*");

/* Jest to for ktory buduje choinke (kawalek)*/
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < spacja; j++)
    {
        Console.Write(" ");
    }

    Console.Write("/");

    for (int j = 0; j < width; j++)
    {
        if (i == 2)
        {
            Console.Write("_");
        }
        else
        {
            Console.Write(" ");
        }
    }

    Console.WriteLine("\\");

    spacja--;
    width += 2;
}
/* Sekcja do robienia pniów*/
if (pien == 1)
{
    for (int i = 0; i < 7; i++)
    {
        Console.Write(" ");
    }
    Console.WriteLine("||");
}
/* 
else if (pien == 2)
{
    int te = 0;
    while (te != 2)
    {
        for (int i = 0; i < 7; i++)
        {
            Console.Write(" ");
        }
        Console.WriteLine("||");
        te++;
    }
}
else if (pien == 3)
{
    int te = 0;
    while (te != 3)
    {
        for (int i = 0; i < 7; i++)
        {
            Console.Write(" ");
        }
        Console.WriteLine("||");
        te++;
    }
}
*/
/* komentarz zebym sie nie poglubil
 zrobic mozliwosc zrobienia wiekszej choinki 
 prezenty z random i tablica
 |Co zrobione|
system pniów
gwiazdka
choinka do wysokosci 3
tablice
 */

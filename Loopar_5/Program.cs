// ==============================
// WHILE LOOP
// ==============================

// En while-loop körs så länge villkoret utvärderas till true.
// Den kan köras noll, en eller flera gånger.

// string name = string.Empty;

// while (name != "fredrik")
// {
//     Console.WriteLine("Gissa ditt namn: ");
//     name = Console.ReadLine();
// }

// Console.WriteLine("Yay! Du gissade rätt!");


// ==============================
// DO-WHILE LOOP
// ==============================

// En do-while-loop körs så länge villkoret utvärderas till true.
// Skillnaden mot while är att do-while alltid körs minst en gång.

// string name = string.Empty;

// do
// {
//     Console.WriteLine("Gissa ditt namn: ");
//     name = Console.ReadLine();
// }
// while (name != "fredrik");

// Console.WriteLine("Yay! Du gissade rätt!");


// ==============================
// WHILE LOOP AS COUNTER
// ==============================

// Exempel på en while-loop som räknar från 1 till 5.

Console.WriteLine("\nExempel som använder WHILE och räknar från 1 till 5:");

int j = 1;

while (j <= 5)
{
    Console.WriteLine(j);
    j++;
}


// ==============================
// FOR LOOP
// ==============================

// En for-loop passar bra när man vet
// hur många gånger loopen ska köras.

Console.WriteLine("\nExempel som använder FOR och räknar från 1 till 5:");

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine(i);
}


// ==============================
// BREAK
// ==============================

// break avslutar loopen direkt.

Console.WriteLine("\nExempel med BREAK:");

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        break;
    }

    Console.WriteLine(i);
}

// När i blir 5 avslutas loopen.
// Därför skrivs bara 1, 2, 3 och 4 ut.


// ==============================
// CONTINUE
// ==============================

// continue hoppar över resten av den aktuella iterationen
// och fortsätter direkt med nästa varv i loopen.

Console.WriteLine("\nExempel med CONTINUE:");

for (int i = 1; i <= 10; i++)
{
    if (i == 5 || i == 8)
    {
        continue;
    }

    Console.WriteLine(i);
}

// 5 och 8 hoppas över.
// Utskriften blir:
// 1, 2, 3, 4, 6, 7, 9, 10


// ==============================
// NESTED LOOPS
// ==============================

// Nested loop (nästlad loop) betyder att en loop
// ligger inuti en annan loop.
//
// För varje varv i den yttre loopen
// körs den inre loopen från början till slut.

Console.WriteLine("\nExempel med nested/nästlad loop:");

for (int y = 1; y <= 5; y++)
{
    for (int x = 1; x <= 9; x++)
    {
        Console.Write(x);
    }

    Console.WriteLine();
}

// Den yttre loopen körs 5 gånger.
// Den inre loopen skriver ut 1 till 9 varje gång.
using System;
using System.Data;

string again = "a";

// Řídicí cyklus aplikace:
// .ToLower() převede vstup na malá písmena, takže program pokračuje při zadání 'a' i 'A'.
// Jakýkoliv jiný vstup program ukončí.
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("*************************************");
    Console.WriteLine("***Fibonacciho posloupnost***");
    Console.WriteLine("*************************************");
    Console.WriteLine("******* ***Sofiia Dron ***************");
    Console.WriteLine("*************************************");
    Console.WriteLine();

    // 1. Počet generovaných čísel (větší než nula)
    Console.Write("Zadejte počet generovaných čísel (přírozené číslo): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste přírozené číslo. Zadejte počet čísel znovu: ");
    }

    // 2. Načtení dolní meze
    Console.Write("Zadejte dolní meze (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // 2. Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
    }



    // 4. Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("====================================");
    Console.WriteLine();

    //Zde budeme pokračovat konkrétním algoritmem

    //Deklarace pole a alokace pole v paměti 
    int[] myRandNumbs = new int[n];

    //Inicializace generátoru náhodnýchh čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); 

    //Generování náhodných čísel a jejích uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    //Maximum
    int max = myRandNumbs[0];

    for (int i = 0; i < n; i++)
    {
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
        }
    }

    //Fibonacciho posloupnost

    string fibonacci = "";

    if (max <= 0)
    {
        fibonacci = "Pro nekladný počet členů nelze Fibonacciho posloupnost vygenerovat";
    }
    else if (max == 1)
    {
        fibonacci = "0";
    }
    //Kvůli datovému typu ulong
    else if (max > 93)
    {
        fibonacci = "Lze vypočítat maximálně 93 členů pomocí tohoto řešení.";
    }
    else
    {
        ulong firstMemb = 0;
        ulong secondMemb = 1;


        //Cylus pro výpočet a výpis požadovaného počtu členů
        for (int i = 0; i < max; i++)
        {
            fibonacci += firstMemb + "; ";
            ulong nextMemb = firstMemb + secondMemb;
            firstMemb = secondMemb;
            secondMemb = nextMemb;

        }
    }



    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Fibonacciho posloupnost: {fibonacci}");
    Console.WriteLine("====================================");
    Console.WriteLine();



    // 6. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}
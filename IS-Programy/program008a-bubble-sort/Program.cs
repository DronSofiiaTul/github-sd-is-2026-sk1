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
    Console.WriteLine("***Generátor pseudonáhodných čísel***");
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

    //Kladná, zaporná, nula
    int zeros = 0;
    int negativeNumb = 0;
    int positiveNumb = 0;
    int evenNumbs = 0;
    int oddNumbs = 0;


    //Generování náhodných čísel a jejich uložení do pole
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        // if (myRandNumbs[i] > 0)
        // {
        //     positiveNumb++;
        // }
        // if (myRandNumbs[i] < 0)
        // {
        //     negativeNumb++;
        // }
        // if (myRandNumbs[i] == 0)
        // {
        //     zeros++;
        // }

        //líp
        if (myRandNumbs[i] < 0)
        {
            negativeNumb++;
        }
        else if (myRandNumbs[i] > 0)
            positiveNumb++;
        else
            zeros++;

        //sudá nebo lichá
        if (myRandNumbs[i] % 2 == 0)
        {
            evenNumbs++;
        }
        else
        {
            oddNumbs++;
        }

    }

    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Počet záporných čísel: {negativeNumb}");
    Console.WriteLine($"Počet kladných čísel: {positiveNumb}");
    Console.WriteLine($"Počet nul: {zeros}");
    Console.WriteLine($"Počet sudých čísel: {evenNumbs}");
    Console.WriteLine($"Počet lichých čísel: {oddNumbs}");
    Console.WriteLine("====================================");
    Console.WriteLine();



    // 6. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}
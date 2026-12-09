using System;
using System.Data;
using System.Diagnostics;

string again = "a";

// Řídicí cyklus aplikace:
// .ToLower() převede vstup na malá písmena, takže program pokračuje při zadání 'a' i 'A'.
// Jakýkoliv jiný vstup program ukončí.
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("*************************************");
    Console.WriteLine("***Generátor - řazení buble sort***");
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

    //===============================
    // Serazení pole pomoci Buble sortu
    //=================================

    long numberCompare = 0; //Počet porovnaní  dvou prvku
    long numberChange = 0; //Počet provedených výměn (prochazení prvků)

    //Stopky pro změření reálného času řazení(můsime využit using System.Diagnostics;)
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    Console.WriteLine();
    Console.WriteLine("Provádím řazení pole pomocí Buble sort algoritmu...");
    Console.WriteLine();


    //Vnější cylus: určuje očet pruchodů poolem (pro n prvků stačí n-1 průchodů)
    for (int i = 0; i < n - 1; i++)
    {
        //Vnitřní cyklus: porovnává sousední prvky a "nejvetší/nejmenší probulbává nakonec)
        //Neprocházime již seřazené prvky ("-i")

        for (int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++;//Zpočitáme porovnání každých prvků;(Předtim to jen procházelo)

            // Pokud je levý prvek větší/menší než pravý, prohodíme je
            if (myRandNumbs[j] > myRandNumbs[j + 1])
            {
                //Prohození hodnot promocí pomocné proměné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange++;
            }
        }


    }

    myStopwatch.Stop();





    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine("Serazená čísla pomocí algoritmu Buble sort");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine();


    //Výpis seřazeného pole 
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine("Analýza algoritmu Buble sort");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");
    Console.WriteLine("====================================");
    Console.WriteLine();



    // 6. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}
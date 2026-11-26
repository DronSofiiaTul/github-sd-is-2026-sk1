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
    Console.WriteLine("***Generátor -  max, min, hodiny***");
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

    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0;
    int posMin = 0;

    //Tady bude 1 protoře to budeme porovnavát s [1], není smysly porovnavát [0] s [0]

    for (int i = 1; i < n; i++)
    {
        //zjišťujeme zda i-tý prvek není větší než aktuální hodnota maxima
        if (myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }
        //zjišťujeme zda i-tý prvek není menší než aktuální hodnota manima
        if (myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }
    int countMax = 0;
    int countMin = 0;
    string posMaxs = "";
    string posMins = "";

    //Počet maxima
    for (int i = 0; i < n; i++)
    {
        if (myRandNumbs[i] == max)
        {
            countMax++;
            posMaxs += i + ";";
        }
    }

    //Počet minima
    for (int i = 0; i < n; i++)
    {
        if (myRandNumbs[i] == min)
        {
            countMin++;
            posMins += i + ";";
        }
    }



    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Počet maximálních hodnot: {countMax}");
    Console.WriteLine($"Pozice všech maximu: {posMaxs}");
    Console.WriteLine();
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního manima: {posMin}");
    Console.WriteLine($"Počet minimálních hodnot: {countMin}");
    Console.WriteLine($"Pozice všech minimu: {posMins}");
    Console.WriteLine("====================================");
    Console.WriteLine();


    //Vykreslení přesýpacích hodin
    if (max >= 3)
    {
        //Vnější cyklus řídi vykreslování jednotlivých rádků
        for (int i = 0; i < max; i++)
        {
            int spaces = 0;//Proměna pro počet úvodních mezer v aktuálním řádku
            int stars = 0;//Proměna pro počet hvězdiček v aktuálním řádku

            if (i < max / 2)
            {
                //Horní polovina
                //počet mezer je přímo úměrný proměne i
                spaces = i;
                //hvězdičky uvýbají o dv na kažem řádku
                stars = max - (2 * i);
            }
            else
            {
                //Dolní polovina
                spaces = max - 1 - i;
                stars = max - (2 * spaces);
            }

            //Samostané vykreslení aktuálního řádku
            //vykrelujeme mezery
            for (int sp = 0; sp < spaces; sp++)
            {
                Console.Write(" ");
            }
            //vykreslujeme hvězdičky
            Console.ForegroundColor = ConsoleColor.Blue;
            for (int st = 0; st < stars; st++)
            {
                Console.Write("*");
            }
            //Přechod na další řádek, ale až potom, co vykreslíme potřebné znaky
            Console.ResetColor();
            Console.WriteLine();

        }
    }
    else
    {
        Console.WriteLine("Maximum je menší než 3 => obrazec se nevykreslí!");
    }


    // 6. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte klávesou Enter: ");
    again = Console.ReadLine() ?? "";
}
using System.Reflection;
using System.Xml.Serialization;

string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"  
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a" )
{
    // Vymazání konzole
    Console.Clear();
    
    // Hlavička programu
    Console.WriteLine("*************************************");
    Console.WriteLine("** Generátor - max, min, hodiny ***");
    Console.WriteLine("** Fibonacciho posloupnost ***");
    Console.WriteLine("*************************************");
    Console.WriteLine("*********** Ondřej Marušák *************");
    Console.WriteLine("*************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Počet generovaných čísel (větší než nula)
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0) {
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet čísel znovu: ");
    }

    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound)) {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě dolní meze): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound) {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste celé číslo větší nebo rovno hodnotě dolní meze. Zadejte horní mez znovu: ");
        Console.ResetColor();
    }

    // Rekapitulace zadaných vstupních hodnot
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.WriteLine("=============================");
    Console.WriteLine();
    Console.WriteLine();

    // Zde budeme pokračovat konkrétním algoritmem
    
    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru nahodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); 

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++)
    {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Hledání maxima, minima a jejich prvních pozic
    int max = myRandNumbs[0];
    int min = myRandNumbs[0];
    int posMax = 0; // pozice prvního maxima
    int posMin = 0; // pozice prvního minima

    for(int i = 1; i < n; i++)
    {
        // zjišťujeme zda i-tý prvek není větší než aktuální hodnota maxima
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }

        // zjišťujeme zda i-tý prvek není menší než aktuální hodnota minima
        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }
    int countMax = 0;
    int countMin = 0;
    // int[] posMaxList = new int[n];
    // int[] posMinList = new int[n];
    for (int i = 0; i < n ; i++)
    {
        if(myRandNumbs[i] == max)
        {
            countMax++;    
        }
        if(myRandNumbs[i] == min)
        {
            countMin++;
        }
    }
    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine($"Počet maxim: {countMax}");
    Console.WriteLine($"Počet minim: {countMin}");
    Console.WriteLine("=============================");

int a = 0;
int b = 1;
int c = 0;
int d = a + b;
if (max <= 0)
    {
        Console.WriteLine("Nelze vypočítat Fibonacciho posloupnost pro vygenerované maximum.");
    }
else if (max == 1)
    {
        Console.WriteLine("Fibonacciho posloupnost pro vygenerované maximum je: 0");
    }
else
    {Console.WriteLine("Fibonacciho posloupnost pro vygenerované maximum je: ");
    Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"{a},");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"{b},");
        Console.ResetColor();
        while (c < max)
        {
                c = a + b;
                if (c % 2 == 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            if (c > max)
            {
                break;
            }
            d = d + c;

        Console.Write($"{c},");
                a = b;
                b = c;
                
        }
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine($"Součet Fibonacciho posloupnosti pro vygenerované maximum je: {d}");
    }

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stislněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
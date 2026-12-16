string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"  
// Jakýkoli jiný vstup program ukončí
while (again.ToLower() == "a")
{
    // Vymazání konzole
    Console.Clear();

    // Hlavička programu (azurová barva)
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("*************************************************");
    Console.WriteLine("***** Kombinovaná úloha (Zkušební zadání) *******");
    Console.WriteLine("*************************************************");
    Console.WriteLine("***************** Tomáš Žižka *******************");
    Console.WriteLine("*************************************************");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine();

    // Počet generovaných čísel (přirozené číslo > 0)
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo): ");
    Console.ResetColor();
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste přirozené číslo. Zadejte znovu počet čísel: ");
        Console.ResetColor();
    }

    // Načtení dolní meze
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Zadejte dolní mez (celé číslo): ");
    Console.ResetColor();
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste celé číslo. Zadejte znovu dolní mez: ");
        Console.ResetColor();
    }

    // Načtení horní meze (musí být >= dolní mezi)
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno dolní mezi): ");
    Console.ResetColor();
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste celé číslo větší nebo rovno dolní mezi. Zadejte znovu horní mez: ");
        Console.ResetColor();
    }

    // Rekapitulace vstupních hodnot
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"Počet čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    Console.ResetColor();

    // Deklarace pole
    int[] numbs = new int[n];

    // Inicializace generátoru náhodných čísel
    // Random myRandNumb = new Random(50); // pevný seed - hodí se pro opakovatelné testování
    Random myRandNumb = new Random();

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
    Console.ResetColor();
    for (int i = 0; i < n; i++)
    {
        numbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{numbs[i]}; ");
    }

    // =========================================================================
    // 1. HLEDÁNÍ MAX A MIN + VŠECHNY JEJICH POZICE V PŮVODNÍM POLI
    // =========================================================================
    // DŮLEŽITÉ: Pozice musíme najít PŘED seřazením pole, jinak se původní pořadí ztratí!
    int max = numbs[0];
    int min = numbs[0];
    for (int i = 1; i < n; i++)
    {
        if (numbs[i] > max)
            max = numbs[i];

        if (numbs[i] < min)
            min = numbs[i];
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("-------------------------------------------------");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write($"Maximum je {max}; všechny pozice maxima (indexy od 0): ");
    for (int i = 0; i < n; i++)
    {
        if (numbs[i] == max)
            Console.Write($"{i}; ");
    }
    Console.ResetColor();

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("-------------------------------------------------");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write($"Minimum je {min}; všechny pozice minima (indexy od 0): ");
    for (int i = 0; i < n; i++)
    {
        if (numbs[i] == min)
            Console.Write($"{i}; ");
    }
    Console.ResetColor();

    // =========================================================================
    // 2. SEŘAZENÍ POLE SESTUPNĚ – PRIMÁRNĚ SHAKER SORT
    // =========================================================================
    // Shaker sort (obousměrné probublávání) zužuje neseřazený úsek zleva (left) i zprava (right)
    int left = 0;
    int right = n - 1;
    bool swapped = true;

    while (left < right && swapped)
    {
        swapped = false;

        // 1. Průchod zleva doprava: nejmenší prvek probublá na pravý okraj
        for (int i = left; i < right; i++)
        {
            if (numbs[i] < numbs[i + 1])
            {
                int tmp = numbs[i];
                numbs[i] = numbs[i + 1];
                numbs[i + 1] = tmp;
                swapped = true;
            }
        }
        right--; // Pravý okraj už je na správném místě

        // Pokud při průchodu doprava nedošlo k žádné výměně, pole je již seřazené
        if (!swapped)
            break;

        swapped = false;

        // 2. Průchod zprava doleva: největší prvek probublá na levý okraj
        for (int i = right; i > left; i--)
        {
            if (numbs[i - 1] < numbs[i])
            {
                int tmp = numbs[i];
                numbs[i] = numbs[i - 1];
                numbs[i - 1] = tmp;
                swapped = true;
            }
        }
        left++; // Levý okraj už je na správném místě
    }

    // -------------------------------------------------------------------------
    // ALTERNATIVA: Sestupný Bubble sort (pro případ, že byste Shaker sort nechtěli)
    // -------------------------------------------------------------------------
    /*
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
        {
            if (numbs[j] < numbs[j + 1])
            {
                int tmp = numbs[j + 1];
                numbs[j + 1] = numbs[j];
                numbs[j] = tmp;
            }
        }
    }
    */

    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Pole po seřazení algoritmem Shaker sort (sestupně): ");
    Console.ForegroundColor = ConsoleColor.Green;
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{numbs[i]}; ");
    }
    Console.ResetColor();

    // =========================================================================
    // 3. DRUHÉ, TŘETÍ A ČTVRTÉ NEJVĚTŠÍ ČÍSLO (SPRÁVNÉ OŠETŘENÍ DUPLICIT)
    // =========================================================================
    // Protože je pole seřazené sestupně, stejné hodnoty leží vždy vedle sebe.
    // Proměnná 'lastValue' uchovává poslední započítanou unikátní hodnotu.
    // Počáteční hodnota 'int.MinValue' zaručí, že hned první prvek numbs[0]
    // bude rozpoznán jako nová unikátní hodnota (s pořadím uniqueCount = 1).
    // POZNÁMKA PRO TEST: Stejně snadno lze najít libovolné k-té největší číslo
    // (např. pro 7. nebo 8. největší stačí změnit číslo v podmínce: uniqueCount == 8).
    int uniqueCount = 0;
    int lastValue = int.MinValue;
    int second = 0, third = 0, fourth = 0;

    for (int i = 0; i < n; i++)
    {
        // Zareagujeme pouze tehdy, když narazíme na číslo odlišné od předchozího
        if (numbs[i] != lastValue)
        {
            uniqueCount++;          // Zvýšíme pořadí unikátní hodnoty (1. = max, 2., 3., 4. ...)
            lastValue = numbs[i];   // Aktualizujeme poslední viděnou unikátní hodnotu

            // Podle aktuálního unikátního pořadí uložíme hledané výsledky
            if (uniqueCount == 2)
                second = numbs[i];
            else if (uniqueCount == 3)
                third = numbs[i];
            else if (uniqueCount == 4)
            {
                fourth = numbs[i];
                break; // Poslední hledané unikátní číslo už máme, zbytek pole nemusíme procházet
            }
        }
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");

    // Výpis 2., 3. a 4. největšího čísla barevně podle toho, zda v poli existují
    if (uniqueCount >= 2)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Druhé největší číslo: {second}");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Druhé největší číslo v poli neexistuje (málo unikátních hodnot).");
    }

    if (uniqueCount >= 3)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Třetí největší číslo: {third}");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Třetí největší číslo v poli neexistuje (málo unikátních hodnot).");
    }

    if (uniqueCount >= 4)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Čtvrté největší číslo: {fourth}");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Čtvrté největší číslo v poli neexistuje (málo unikátních hodnot).");
    }
    Console.ResetColor();

    // =========================================================================
    // 4. VÝPOČET MEDIÁNU ZE SEŘAZENÉHO POLE
    // =========================================================================
    int median;
    if (n % 2 == 1)
    {
        // Lichý počet prvků: prostřední prvek
        median = numbs[n / 2];
    }
    else
    {
        // Sudý počet prvků: celočíselný průměr dvou prostředních prvků
        median = (numbs[n / 2 - 1] + numbs[n / 2]) / 2;
    }

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Medián generovaných čísel: {median}");
    Console.ResetColor();

    // =========================================================================
    // 5. ČTVRTÉ NEJVĚTŠÍ ČÍSLO PŘEVEDENÉ DO BINÁRNÍ (DVOJKOVÉ) SOUSTAVY
    // =========================================================================
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    if (uniqueCount >= 4 && fourth >= 0)
    {
        string bin = "";
        int x = fourth;

        if (x == 0)
        {
            bin = "0";
        }
        else
        {
            // Postupné dělení dvěma; zbytek vždy připojujeme ZLEVA před dosavadní řetězec
            while (x > 0)
            {
                bin = (x % 2) + bin;
                x /= 2;
            }
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Čtvrté největší číslo v binární soustavě: {fourth}(2) = {bin}");
    }
    else if (uniqueCount < 4)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Převod do binární soustavy nelze provést – 4. největší číslo neexistuje.");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Převod do binární soustavy nelze provést – 4. největší číslo ({fourth}) je záporné.");
    }
    Console.ResetColor();

    // =========================================================================
    // 6. OBRAZEC (KŘÍŽ): VÝŠKA PODLE MEDIÁNU, ŠÍŘKA PODLE TŘETÍHO NEJVĚTŠÍHO ČÍSLA
    // =========================================================================
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("=================================================");
    int height = median;
    int width = third;

    if (uniqueCount >= 3 && height >= 3 && width >= 2 && height <= 45 && width <= 40)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Obrazec - kříž (výška = medián = {height}; šířka = 3. největší = {width}):");
        Console.WriteLine();

        // Samotný obrazec vykreslíme purpurovou (Magenta) barvou
        Console.ForegroundColor = ConsoleColor.Magenta;

        // Výška horního a dolního ramene kříže (celočíselná třetina celkové výšky)
        int part = height / 3;

        // Určení šířky svislého ramene ('smallWidth') a levého odsazení ('indent')
        // podle toho, zda je celková šířka sudá nebo lichá (kvůli zachování symetrie)
        int smallWidth;
        int indent;

        if (width % 2 == 0)
        {
            smallWidth = 2;              // Sudá šířka -> středový sloupec má 2 hvězdičky
            indent = (width - 2) / 2;
        }
        else
        {
            smallWidth = 3;              // Lichá šířka -> středový sloupec má 3 hvězdičky
            indent = (width - 3) / 2;
        }

        for (int i = 0; i < height; i++)
        {
            // 1. Horní rameno kříže
            if (i < part)
            {
                for (int s = 0; s < indent; s++)
                    Console.Write("  ");

                for (int j = 0; j < smallWidth; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
            // 2. Prostřední vodorovná příčka kříže (plná šířka)
            else if (i < height - part)
            {
                for (int j = 0; j < width; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
            // 3. Dolní rameno kříže
            else
            {
                for (int s = 0; s < indent; s++)
                    Console.Write("  ");

                for (int j = 0; j < smallWidth; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
        }
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Obrazec nelze vykreslit (výška = {height}, šířka = {width} – rozměry musí být kladné a v limitu konzole).");
    }
    Console.ResetColor();

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    Console.ResetColor();
    again = Console.ReadLine() ?? "";
}

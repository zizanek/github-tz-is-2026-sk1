string again = "a";

// Řídící cyklus programu – umožňuje opakované spuštění bez nutnosti program zavírat
// Metoda .ToLower() převede vstup na malá písmena (funguje tedy zadání 'a' i 'A')
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("*************************************************");
    Console.WriteLine("**** Ciferný součet a součin - textový vstup ****");
    Console.WriteLine("*************************************************");
    Console.WriteLine("***************** Tomáš Žižka *******************");
    Console.WriteLine("*************************************************");
    Console.WriteLine();
    Console.WriteLine();

    // Načtení vstupu jako textového řetězce (string)
    // Operátor ?? "" (null-coalescing) zajistí, že pokud uživatel ukončí vstup (např. Ctrl+Z),
    // uloží se prázdný řetězec místo hodnoty null (zabraňuje varování kompilátoru CS8600)
    Console.Write("Zadejte libovolný text obsahující číslice: ");
    string input = Console.ReadLine() ?? "";

    // Příprava proměnných pro výpočty
    int sum = 0;         // Neutrální prvek pro sčítání je 0 (přičtení nuly nezmění výsledek)
    int product = 1;     // Neutrální prvek pro násobení je 1 (násobení jedničkou nezmění výsledek)
    int digitCount = 0;  // Počítadlo nalezených číslic – pomůže odlišit situaci, kdy v textu žádná cifra není

    // Cyklus foreach postupně projde celý řetězec znak po znaku (datový typ char)
    foreach (char digitChar in input)
    {
        // Metoda char.IsDigit() ověří, zda je aktuální znak číslice ('0' až '9')
        // Písmena, mezery, znaménko mínus nebo interpunkci program bezpečně přeskočí
        if (char.IsDigit(digitChar))
        {
            // Převod znaku (char) na celé číslo (int):
            // Znak nejprve převedeme na jednoznakový řetězec (.ToString()) a ten parsujeme na číslo
            // (Alternativní zápis přes ASCII hodnoty by byl: int digit = digitChar - '0';)
            int digit = int.Parse(digitChar.ToString());

            // Zkrácený zápis přičtení a vynásobení (ekvivalentní: sum = sum + digit)
            sum += digit;
            product *= digit;

            // Zvýšíme počet nalezených číslic o jedničku
            digitCount++;
        }
    }

    // Výpis výsledků
    Console.WriteLine();
    Console.WriteLine("=================================================");

    // Větvení podle toho, zda program v textu našel alespoň jednu číslici
    if (digitCount > 0)
    {
        Console.WriteLine($"Počet nalezených číslic v textu \"{input}\": {digitCount}");
        Console.WriteLine($"Součet cifer = {sum}");
        Console.WriteLine($"Součin cifer = {product}");
    }
    else
    {
        // Pokud v textu nebyla žádná číslice, nevypíšeme zavádějící součin 1, ale upozornění
        Console.WriteLine($"Zadaný text \"{input}\" neobsahuje žádné číslice.");
    }

    Console.WriteLine("=================================================");

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
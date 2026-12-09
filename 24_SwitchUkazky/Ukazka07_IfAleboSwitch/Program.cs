// ===== 07 – if alebo switch? =====
// Ukáž:       rovnaký program zapísaný dvoma spôsobmi. Oba dajú rovnaký výsledok.
//             switch sa hodí, keď jednu premennú porovnávame s konkrétnymi hodnotami (==).
//             Na rozsahy (>=, <, intervaly) potrebujeme if.
// Skús zmeniť: light na "cervena", "zlta", "zelena", "modra".

string light = "zlta";

// Verzia 1: if / else if
if (light == "cervena")
{
    Console.WriteLine("if:     Stoj");
}
else if (light == "zlta")
{
    Console.WriteLine("if:     Priprav sa");
}
else if (light == "zelena")
{
    Console.WriteLine("if:     Chod");
}
else
{
    Console.WriteLine("if:     Porucha semaforu");
}

// Verzia 2: switch
switch (light)
{
    case "cervena":
        Console.WriteLine("switch: Stoj");
        break;
    case "zlta":
        Console.WriteLine("switch: Priprav sa");
        break;
    case "zelena":
        Console.WriteLine("switch: Chod");
        break;
    default:
        Console.WriteLine("switch: Porucha semaforu");
        break;
}

// Rozsahy: tu je správny nástroj if
int temperature = 22;
if (temperature < 0)
{
    Console.WriteLine("Teplota " + temperature + ": mraz");
}
else if (temperature < 15)
{
    Console.WriteLine("Teplota " + temperature + ": chladno");
}
else if (temperature < 25)
{
    Console.WriteLine("Teplota " + temperature + ": prijemne");
}
else
{
    Console.WriteLine("Teplota " + temperature + ": teplo");
}

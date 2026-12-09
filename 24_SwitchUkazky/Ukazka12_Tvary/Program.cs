// ===== 12 – Rozpoznávanie tvarov (bonusové cvičenie 2 z lekcie) =====
// Ukáž:       počet strán na názov tvaru. Hodnoty 7 až 10 zdieľajú vetvu.
//             switch nevie rozsahy (napr. "viac ako 10"), preto v default použijeme if.
// Skús zmeniť: sides na 3, 4, 8, 11 a 2.

int sides = 6;
string shape;

switch (sides)
{
    case 3:
        shape = "trojuholnik";
        break;
    case 4:
        shape = "stvorec";
        break;
    case 5:
        shape = "patuholnik";
        break;
    case 6:
        shape = "sestuholnik";
        break;
    case 7:
    case 8:
    case 9:
    case 10:
        shape = "viacuholnik";
        break;
    default:
        if (sides > 10)
        {
            shape = "mnohouholnik";
        }
        else
        {
            shape = "neplatny pocet stran";
        }
        break;
}

Console.WriteLine("Pocet stran: " + sides);
Console.WriteLine("Tvar: " + shape);

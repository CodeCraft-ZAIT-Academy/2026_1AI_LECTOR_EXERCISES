// ===== 05 – switch nad textom =====
// Ukáž:       switch funguje aj s textom (string). Hodnoty case sú v úvodzovkách.
//             "Sobota" a "Nedela" zdieľajú jednu vetvu (víkend).
// Skús zmeniť: dayOfWeek na "Pondelok", "Piatok", "Nedela", "Streda".

string dayOfWeek = "Sobota";

switch (dayOfWeek)
{
    case "Pondelok":
        Console.WriteLine("Zaciatok tyzdna");
        break;
    case "Piatok":
        Console.WriteLine("Koniec tyzdna");
        break;
    case "Sobota":
    case "Nedela":
        Console.WriteLine("Vikend");
        break;
    default:
        Console.WriteLine("Stred tyzdna");
        break;
}

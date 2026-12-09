// Úloha 20: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Koniec tyzdna

string day = "PIATOK";

switch (day)
{
    case "piatok":
        Console.WriteLine("Koniec tyzdna");
        break;
    case "pondelok":
        Console.WriteLine("Zaciatok tyzdna");
        break;
    default:
        Console.WriteLine("Stred tyzdna");
        break;
}

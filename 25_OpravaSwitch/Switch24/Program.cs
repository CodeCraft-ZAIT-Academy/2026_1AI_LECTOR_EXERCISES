// Úloha 24: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Anna byva v kraji: Zilinsky kraj

string name = "Anna";
string city = "Zilina";
string region;

switch (name)
{
    case "Zilina":
        region = "Zilinsky kraj";
        break;
    case "Kosice":
        region = "Kosicky kraj";
        break;
    case "Bratislava":
        region = "Bratislavsky kraj";
        break;
    default:
        region = "Neznamy kraj";
        break;
}

Console.WriteLine(name + " byva v kraji: " + region);

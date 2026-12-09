// ===== 13 – Smer kompasu (bonusové cvičenie 3 z lekcie) =====
// Ukáž:       case nemusia ísť po jednom: 0, 90, 180, 270. Ostatné hodnoty idú do default.
// Skús zmeniť: degrees na 0, 90, 180, 270 a 45.
//             Rozšír o 45 ("Severovychod"), 135, 225, 315.

int degrees = 270;

switch (degrees)
{
    case 0:
        Console.WriteLine("Sever");
        break;
    case 90:
        Console.WriteLine("Vychod");
        break;
    case 180:
        Console.WriteLine("Juh");
        break;
    case 270:
        Console.WriteLine("Zapad");
        break;
    default:
        Console.WriteLine("Neplatny smer");
        break;
}

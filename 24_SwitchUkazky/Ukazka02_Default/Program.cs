// ===== 02 – default =====
// Ukáž:       default sa vykoná, keď sa nezhoduje žiadny case (ako else pri if).
// Skús zmeniť: dayOfWeek na 1 až 7, potom na 0 a 8. Zakomentuj default a skús 8 znova.

int dayOfWeek = 8;

switch (dayOfWeek)
{
    case 1:
        Console.WriteLine("Pondelok");
        break;
    case 2:
        Console.WriteLine("Utorok");
        break;
    case 3:
        Console.WriteLine("Streda");
        break;
    case 4:
        Console.WriteLine("Stvrtok");
        break;
    case 5:
        Console.WriteLine("Piatok");
        break;
    case 6:
        Console.WriteLine("Sobota");
        break;
    case 7:
        Console.WriteLine("Nedela");
        break;
    default:
        Console.WriteLine("Neplatny den");
        break;
}

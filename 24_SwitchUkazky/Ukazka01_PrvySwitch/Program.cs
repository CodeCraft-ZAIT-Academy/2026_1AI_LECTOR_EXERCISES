// ===== 01 – Prvý switch =====
// Ukáž:       switch porovná hodnotu premennej s každým case. Vykoná sa ten, ktorý sa zhoduje.
//             break vyskočí zo switch. Ostatné case sa preskočia.
// Skús zmeniť: dayOfWeek na 1, 5 alebo 7. Čo sa stane pri 0 alebo 9? (Nevypíše sa nič: chýba default.)

int dayOfWeek = 3;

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
}

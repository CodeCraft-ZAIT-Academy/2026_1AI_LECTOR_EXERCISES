// Úloha 1: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Streda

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
    case 4:
        Console.WriteLine("Stvrtok");
        break;
    default:
        Console.WriteLine("Iny den");
        break;
}

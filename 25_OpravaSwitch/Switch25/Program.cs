// Úloha 25: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Tridsiatnik

int age = 37;

switch (age % 10)
{
    case 1:
        Console.WriteLine("Tinedzer");
        break;
    case 2:
        Console.WriteLine("Dvadsiatnik");
        break;
    case 3:
        Console.WriteLine("Tridsiatnik");
        break;
    case 4:
        Console.WriteLine("Styridsiatnik");
        break;
    default:
        Console.WriteLine("Iny vek");
        break;
}

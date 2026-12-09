// Úloha 28: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Obrovske cislo

int number = 150;

switch (number)
{
    case int n when n > 10:
        Console.WriteLine("Velke cislo");
        break;
    case int n when n > 100:
        Console.WriteLine("Obrovske cislo");
        break;
    default:
        Console.WriteLine("Male cislo");
        break;
}

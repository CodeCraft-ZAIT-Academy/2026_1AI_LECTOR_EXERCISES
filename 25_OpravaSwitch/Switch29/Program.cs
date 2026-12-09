// Úloha 29: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Desatinne cislo

object value = 3.14;

switch (value)
{
    case int:
        Console.WriteLine("Desatinne cislo");
        break;
    case double:
        Console.WriteLine("Cele cislo");
        break;
    case string:
        Console.WriteLine("Text");
        break;
    default:
        Console.WriteLine("Iny typ");
        break;
}

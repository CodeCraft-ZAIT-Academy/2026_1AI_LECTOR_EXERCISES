// Úloha 18: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Text: ahoj

object value = "ahoj";

switch (value)
{
    case int number:
        Console.WriteLine("Cele cislo: " + number);
        break;
    case string text:
        Console.WriteLine("Text: " + (int)value);
        break;
    default:
        Console.WriteLine("Iny typ");
        break;
}

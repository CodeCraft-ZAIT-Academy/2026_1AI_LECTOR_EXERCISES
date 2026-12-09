// Úloha 27: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Super, suhlasis.

string answer = " ano ";

switch (answer)
{
    case "ano":
        Console.WriteLine("Super, suhlasis.");
        break;
    case "nie":
        Console.WriteLine("Skoda, nesuhlasis.");
        break;
    default:
        Console.WriteLine("Nerozumiem odpovedi.");
        break;
}

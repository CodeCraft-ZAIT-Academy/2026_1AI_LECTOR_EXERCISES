// Úloha 17: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Delenie nulou nie je mozne

int a = 10;
int b = 0;
string operation = "/";

switch (operation)
{
    case "+":
        Console.WriteLine(a + b);
        break;
    case "/":
        Console.WriteLine(a / b);
        break;
    default:
        Console.WriteLine("Neznama operacia");
        break;
}

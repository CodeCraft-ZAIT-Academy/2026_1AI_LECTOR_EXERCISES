// Úloha 21: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   10 - 4 = 6

int a = 10;
int b = 4;
string op = "-";
int result;

switch (op)
{
    case "+":
        result = a + b;
        break;
    case "-":
        result = a + b;
        break;
    case "*":
        result = a * b;
        break;
    default:
        result = 0;
        break;
}

Console.WriteLine(a + " " + op + " " + b + " = " + result);

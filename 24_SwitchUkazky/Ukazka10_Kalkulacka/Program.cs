// ===== 10 – Kalkulačka (bonusové cvičenie 1 z lekcie, interaktívna) =====
// Ukáž:       operátor je text a switch vyberie operáciu. Pri delení je vnútri case ešte if (delenie nulou).
// Skús zmeniť: spusti s operátormi +, -, *, / a s niečím neplatným (napr. %). Deľ nulou.

Console.Write("Zadaj prve cislo: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Zadaj operator (+, -, *, /): ");
string op = Console.ReadLine();

Console.Write("Zadaj druhe cislo: ");
int b = int.Parse(Console.ReadLine());

switch (op)
{
    case "+":
        Console.WriteLine(a + " + " + b + " = " + (a + b));
        break;
    case "-":
        Console.WriteLine(a + " - " + b + " = " + (a - b));
        break;
    case "*":
        Console.WriteLine(a + " * " + b + " = " + (a * b));
        break;
    case "/":
        if (b == 0)
        {
            Console.WriteLine("Delenie nulou nie je mozne.");
        }
        else
        {
            Console.WriteLine(a + " / " + b + " = " + ((double)a / b));
        }
        break;
    default:
        Console.WriteLine("Neznamy operator: " + op);
        break;
}

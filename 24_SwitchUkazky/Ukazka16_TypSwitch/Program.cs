// ===== 16 – switch podľa typu =====
// Ukáž:       switch môže rozlíšiť TYP hodnoty (case int n, case string s).
//             Podmienka "when" pridá ďalšie kritérium. Poradie case je dôležité: platí prvý, ktorý sedí.
// Skús zmeniť: value na -5, 0, "ahoj", true, 3.14 a null.

object value = 42;

switch (value)
{
    case int n when n < 0:
        Console.WriteLine("Zaporne cele cislo: " + n);
        break;
    case int n when n == 0:
        Console.WriteLine("Nula");
        break;
    case int n:
        Console.WriteLine("Kladne cele cislo: " + n);
        break;
    case string s:
        Console.WriteLine("Text s dlzkou " + s.Length);
        break;
    case bool b:
        Console.WriteLine("Logicka hodnota: " + b);
        break;
    case null:
        Console.WriteLine("Ziadna hodnota (null)");
        break;
    default:
        Console.WriteLine("Iny typ");
        break;
}

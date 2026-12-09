// ===== 15 – Galéria pascí =====
// Ukáž:       správny kód je aktívny, chybná verzia je v komentári aj s kódom chyby.
//             Odkomentuj chybnú verziu (a správnu zakomentuj), spusti a prečítaj hlásenie kompilátora.

int number = 2;

// --- Pasca 1: chýba break -------------------------------------------------
// ZLE:  case 1:
//           Console.WriteLine("1) Jedna");
//       case 2:                      -> chyba CS0163 (case musí končiť break)
switch (number)
{
    case 1:
        Console.WriteLine("1) Jedna");
        break;
    case 2:
        Console.WriteLine("1) Dva");
        break;
}

// --- Pasca 2: viac hodnôt v jednom case -----------------------------------
// ZLE:  case 1, 2:                   -> chyba CS1003 (čiarka nie je dovolená)
switch (number)
{
    case 1:
    case 2:
        Console.WriteLine("2) Jedna alebo dva");
        break;
}

// --- Pasca 3: dvojbodka namiesto bodkočiarky ------------------------------
// ZLE:  case 1;                      -> chyba CS1003 (za case patrí dvojbodka)
switch (number)
{
    case 2:
        Console.WriteLine("3) Dva");
        break;
}

// --- Pasca 4: rovnaký case dvakrát ----------------------------------------
// ZLE:  case 2: ... a ešte raz case 2:  -> chyba CS0152
switch (number)
{
    case 1:
        Console.WriteLine("4) Jedna");
        break;
    case 2:
        Console.WriteLine("4) Dva");
        break;
}

// --- Pasca 5: rovnaký názov premennej vo dvoch case ----------------------
// ZLE:  case 1: string text = "A"; break;
//       case 2: string text = "B"; break;     -> chyba CS0128 (case nemá vlastný blok)
string text;
switch (number)
{
    case 1:
        text = "A";
        break;
    case 2:
        text = "B";
        break;
    default:
        text = "?";
        break;
}
Console.WriteLine("5) " + text);

// --- Pasca 6: text v apostrofoch ------------------------------------------
// ZLE:  switch ("a") { case 'a': ...   -> chyba CS0029 (text je v "", apostrofy sú pre jeden znak)
string letter = "b";
switch (letter)
{
    case "a":
        Console.WriteLine("6) a");
        break;
    case "b":
        Console.WriteLine("6) b");
        break;
}

// --- Pasca 7: switch výraz bez _ ------------------------------------------
// ZLE:  number switch { 1 => "jeden", 2 => "dva" }   a number = 3
//       -> varovanie CS8509 a za behu chyba SwitchExpressionException
string description = number switch
{
    1 => "jeden",
    2 => "dva",
    _ => "ine"
};
Console.WriteLine("7) " + description);

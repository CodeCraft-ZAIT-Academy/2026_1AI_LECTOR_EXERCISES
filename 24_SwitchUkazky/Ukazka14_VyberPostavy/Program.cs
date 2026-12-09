// ===== 14 – Výber postavy do hry (interaktívna) =====
// Ukáž:       jeden switch nastaví viac premenných naraz (meno, život, útok).
//             Vstup je text "1", "2", "3", preto majú case úvodzovky.
// Skús zmeniť: pridaj štvrtú postavu "4 - Zlodej". Zadaj aj neplatnú voľbu.

Console.WriteLine("Vyber si postavu:");
Console.WriteLine("1 - Bojovnik");
Console.WriteLine("2 - Carodej");
Console.WriteLine("3 - Lukostrelec");
string choice = Console.ReadLine();

string name;
int health;
int damage;

switch (choice)
{
    case "1":
        name = "Bojovnik";
        health = 120;
        damage = 15;
        break;
    case "2":
        name = "Carodej";
        health = 70;
        damage = 30;
        break;
    case "3":
        name = "Lukostrelec";
        health = 90;
        damage = 20;
        break;
    default:
        name = "Obycajny clovek";
        health = 50;
        damage = 5;
        break;
}

Console.WriteLine();
Console.WriteLine("Hras za: " + name);
Console.WriteLine("Zivot:   " + health);
Console.WriteLine("Utok:    " + damage);

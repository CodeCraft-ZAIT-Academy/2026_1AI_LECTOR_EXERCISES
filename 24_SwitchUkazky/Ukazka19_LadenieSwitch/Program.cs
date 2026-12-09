// ===== 19 – Krokovanie switch v debuggeri (príbeh) =====
// Ukáž:       debugger (F10) PRESKOČÍ nezhodné case a skočí rovno na ten, ktorý sedí.
//             Vnorený switch: po jeho break sa pokračuje v ďalšom riadku vonkajšieho case.
// Skús:       1. Breakpoint (F9) na riadok  switch (room)  a spusti s F5.
//             2. Krokuj F10 a sleduj okno Locals (room, action).
//             3. Zmeň room na 2 a potom na 3 a krokuj znova.
// Otázky:     STOP 1: na ktorý riadok skočí šípka po switch (room)?
//             STOP 2: na ktorý riadok skočí po switch (action)?
//             STOP 3: ktoré riadky sa preskočili?

int room = 1;
string action = "otvor";

switch (room)                       // STOP 1
{
    case 1:
        Console.WriteLine("Si v kuchyni.");
        switch (action)             // STOP 2
        {
            case "otvor":
                Console.WriteLine("Otvoril si chladnicku.");
                break;
            case "zavri":
                Console.WriteLine("Zavrel si chladnicku.");
                break;
            default:
                Console.WriteLine("Nerozumiem prikazu.");
                break;
        }
        break;
    case 2:
        Console.WriteLine("Si v obyvacke.");
        break;
    default:
        Console.WriteLine("Si niekde inde.");
        break;
}

Console.WriteLine("Koniec kola.");     // STOP 3

// ===== 06 – Veľké a malé písmená =====
// Ukáž:       texty sa porovnávajú presne: "Start" a "start" sú rôzne hodnoty.
//             Riešenie: switch (command.ToLower()).
// Skús zmeniť: command na "start", "START", "Stop", "pauza".

string command = "Start";

Console.WriteLine("--- switch priamo nad textom ---");
switch (command)
{
    case "start":
        Console.WriteLine("Hra sa spusta");
        break;
    case "stop":
        Console.WriteLine("Hra konci");
        break;
    default:
        Console.WriteLine("Neznamy prikaz: " + command);
        break;
}

Console.WriteLine("--- switch nad command.ToLower() ---");
switch (command.ToLower())
{
    case "start":
        Console.WriteLine("Hra sa spusta");
        break;
    case "stop":
        Console.WriteLine("Hra konci");
        break;
    default:
        Console.WriteLine("Neznamy prikaz: " + command);
        break;
}

// ===== 09 – Prevodník mesiacov (bonusové cvičenie 4 z lekcie) =====
// Ukáž:       to isté dvoma spôsobmi. Switch výraz je kratší, keď len priraďujeme hodnotu.
// Skús zmeniť: month na 1, 7, 12 a 13.

int month = 11;

// Spôsob 1: klasický switch
string name1;
switch (month)
{
    case 1: name1 = "Januar"; break;
    case 2: name1 = "Februar"; break;
    case 3: name1 = "Marec"; break;
    case 4: name1 = "April"; break;
    case 5: name1 = "Maj"; break;
    case 6: name1 = "Jun"; break;
    case 7: name1 = "Jul"; break;
    case 8: name1 = "August"; break;
    case 9: name1 = "September"; break;
    case 10: name1 = "Oktober"; break;
    case 11: name1 = "November"; break;
    case 12: name1 = "December"; break;
    default: name1 = "Neplatny mesiac"; break;
}

// Spôsob 2: switch výraz
string name2 = month switch
{
    1 => "Januar",
    2 => "Februar",
    3 => "Marec",
    4 => "April",
    5 => "Maj",
    6 => "Jun",
    7 => "Jul",
    8 => "August",
    9 => "September",
    10 => "Oktober",
    11 => "November",
    12 => "December",
    _ => "Neplatny mesiac"
};

Console.WriteLine("Klasicky switch:  " + name1);
Console.WriteLine("Switch vyraz:     " + name2);

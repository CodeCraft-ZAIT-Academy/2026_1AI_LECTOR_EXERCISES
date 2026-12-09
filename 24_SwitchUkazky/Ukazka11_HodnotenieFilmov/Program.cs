// ===== 11 – Hodnotenie filmov (cvičenie z lekcie) =====
// Ukáž:       čísla 1 až 5 na popis. Iné číslo patrí do default.
//             V lekcii je to metóda GetRatingDescription, tu zatiaľ len premenná.
// Skús zmeniť: rating na 1, 3, 5, 0 a 6.

int rating = 4;

// Klasický switch
string description;
switch (rating)
{
    case 1:
        description = "Velmi zly";
        break;
    case 2:
        description = "Zly";
        break;
    case 3:
        description = "Priemerny";
        break;
    case 4:
        description = "Dobry";
        break;
    case 5:
        description = "Vyborny";
        break;
    default:
        description = "Neplatne hodnotenie";
        break;
}

// Switch výraz
string description2 = rating switch
{
    1 => "Velmi zly",
    2 => "Zly",
    3 => "Priemerny",
    4 => "Dobry",
    5 => "Vyborny",
    _ => "Neplatne hodnotenie"
};

Console.WriteLine("Hodnotenie " + rating + ": " + description);
Console.WriteLine("Hodnotenie " + rating + ": " + description2);

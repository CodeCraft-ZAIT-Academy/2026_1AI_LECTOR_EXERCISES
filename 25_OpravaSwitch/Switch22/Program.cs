// Úloha 22: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Hodnotenie 5: Vyborny

int rating = 5;
string description;

switch (rating)
{
    case 0:
        description = "Velmi zly";
        break;
    case 1:
        description = "Zly";
        break;
    case 2:
        description = "Priemerny";
        break;
    case 3:
        description = "Dobry";
        break;
    case 4:
        description = "Vyborny";
        break;
    default:
        description = "Neplatne hodnotenie";
        break;
}

Console.WriteLine("Hodnotenie " + rating + ": " + description);

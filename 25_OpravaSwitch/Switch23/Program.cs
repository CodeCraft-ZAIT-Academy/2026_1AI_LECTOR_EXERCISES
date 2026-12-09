// Úloha 23: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Mesiac 2 ma 28 dni.

int month = 2;
int days;

switch (month)
{
    case 1:
    case 2:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        days = 31;
        break;
    case 4:
    case 6:
    case 9:
    case 11:
        days = 30;
        break;
    default:
        days = 28;
        break;
}

Console.WriteLine("Mesiac " + month + " ma " + days + " dni.");

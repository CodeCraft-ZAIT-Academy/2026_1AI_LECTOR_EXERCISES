// ===== 04 – Viac hodnôt, jedna vetva =====
// Ukáž:       viac case pod sebou (bez príkazov medzi nimi) spolu zdieľajú jednu vetvu.
//             Zapíšeme tak "alebo": mesiace 1, 3, 5... majú rovnaký počet dní.
// Skús zmeniť: month na 1, 2, 4, 12 a 13.

int month = 4;
int days;

switch (month)
{
    case 1:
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
    case 2:
        days = 28;
        break;
    default:
        days = 0;
        break;
}

if (days > 0)
{
    Console.WriteLine("Mesiac " + month + " ma " + days + " dni.");
}
else
{
    Console.WriteLine("Neplatny mesiac.");
}

// ===== 03 – Viac príkazov v case =====
// Ukáž:       v jednom case môže byť viac príkazov. Každý case MUSÍ skončiť príkazom break.
// Skús zmeniť: pizza na 1, 2, 3 a 4.
//             Potom vymaž break pri case 2 a pozri chybu CS0163 (v C# sa nedá "prepadnúť" do ďalšieho case).

int pizza = 2;
string name;
int price;

switch (pizza)
{
    case 1:
        name = "Margherita";
        price = 6;
        break;
    case 2:
        name = "Salama";
        price = 8;
        break;
    case 3:
        name = "Quattro formaggi";
        price = 9;
        break;
    default:
        name = "Neznama pizza";
        price = 0;
        break;
}

Console.WriteLine("Pizza: " + name);
Console.WriteLine("Cena: " + price + " EUR");

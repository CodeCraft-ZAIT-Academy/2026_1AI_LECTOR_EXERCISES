// ===== 08 – Switch výraz =====
// Ukáž:       switch výraz VRACIA hodnotu, ktorú priradíme do premennej.
//             Namiesto case/break píšeme  hodnota => výsledok,  namiesto default píšeme _
//             Vetvy oddeľujú čiarky a za celým výrazom je bodkočiarka.
// Skús zmeniť: number na 1, 2, 5. Pridaj vlastnú vetvu 4 => "styri".

int number = 3;

string numberDescription = number switch
{
    1 => "jeden",
    2 => "dva",
    3 => "tri",
    _ => "nezname cislo"
};

Console.WriteLine(numberDescription);

// Výsledok sa dá použiť aj vo výpočte
string size = "M";
int price = size switch
{
    "S" => 2,
    "M" => 3,
    "L" => 4,
    _ => 0
};
Console.WriteLine("Kava " + size + " stoji " + price + " EUR");

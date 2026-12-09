// ===== 17 – Bonus: rozsahy a "or" v switch (nad rámec lekcie, C# 9) =====
// Ukáž:       switch výraz vie aj porovnania (>=, <) a spájanie or / and.
//             Zhodnotenie podľa bodov nahradí dlhý reťazec if / else if.
// Skús zmeniť: score na 95, 75, 49 a 100. Zmeň aj dayNumber na 1 až 8.

int score = 85;

string mark = score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    >= 50 => "E",
    _ => "FX"
};
Console.WriteLine("Body: " + score + ", znamka: " + mark);

// "or" a "and": viac hodnôt alebo interval
int dayNumber = 6;
string dayType = dayNumber switch
{
    6 or 7 => "vikend",
    >= 1 and <= 5 => "pracovny den",
    _ => "neplatny den"
};
Console.WriteLine("Den " + dayNumber + ": " + dayType);

// Úloha 15: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   jeden

int number = 1;

string text = number switch
{
    _ => "ine cislo",
    1 => "jeden",
    2 => "dva"
};

Console.WriteLine(text);

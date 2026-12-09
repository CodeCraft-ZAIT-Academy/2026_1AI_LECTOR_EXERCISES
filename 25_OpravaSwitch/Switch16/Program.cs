// Úloha 16: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   ine cislo

int number = 4;

string text = number switch
{
    1 => "jeden",
    2 => "dva",
    3 => "tri"
};

Console.WriteLine(text);

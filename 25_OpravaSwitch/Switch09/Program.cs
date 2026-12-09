// Úloha 9: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   ine

int number = 5;

string text = number switch
{
    1 => "jeden",
    2 => "dva",
    default => "ine"
};

Console.WriteLine(text);

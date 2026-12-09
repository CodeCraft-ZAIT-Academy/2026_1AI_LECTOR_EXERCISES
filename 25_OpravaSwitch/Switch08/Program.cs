// Úloha 8: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   dva

int number = 2;

string text = number switch
{
    1 => "jeden",
    2 => "dva",
    _ => "ine"
}

Console.WriteLine(text);

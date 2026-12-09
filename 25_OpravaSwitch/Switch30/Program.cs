// Úloha 30: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Dalsia farba: zelena

string light = "cervena";

string next = light switch
{
    "cervena" => "zelena",
    "zelena" => "zlta",
    "zlta" => "cervena",
    _ => "porucha"
};

Console.WriteLine("Dalsia farba: " + light);

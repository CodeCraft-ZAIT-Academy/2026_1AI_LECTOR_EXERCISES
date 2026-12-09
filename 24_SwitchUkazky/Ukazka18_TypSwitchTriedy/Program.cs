// ===== 18 – Bonus: switch podľa typu s triedami (príklad z lekcie) =====
// Ukáž:       to isté ako v lekcii: Circle a Rectangle (štvorec je obdĺžnik s rovnakými stranami).
//             Triedy sú nižšie pod príkazmi. Táto ukážka patrí až do témy Triedy (OOP).
// Skús zmeniť: namiesto Circle vytvor Rectangle a nastav mu Width a Height (rovnaké = štvorec).

object shape = new Circle();

switch (shape)
{
    case Circle c:
        Console.WriteLine("Je to kruh s polomerom " + c.Radius);
        break;
    case Rectangle r when r.Width == r.Height:
        Console.WriteLine("Je to stvorec so stranou " + r.Width);
        break;
    case Rectangle r:
        Console.WriteLine("Je to obdlznik " + r.Width + " x " + r.Height);
        break;
    default:
        Console.WriteLine("Neznamy tvar");
        break;
}

public class Circle
{
    public int Radius { get; set; } = 5;
}

public class Rectangle
{
    public int Width { get; set; } = 4;
    public int Height { get; set; } = 4;
}

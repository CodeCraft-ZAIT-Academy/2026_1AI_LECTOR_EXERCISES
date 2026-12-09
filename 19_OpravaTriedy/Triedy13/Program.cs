// Úloha 13: Oprav program tak, aby fungoval správne.
// Očakávaný výstup:
//   Rex
//   Max

Dog dog = new Dog();
dog.Name = "Rex";
Console.WriteLine(dog.Name);

Dog dog1 = new Dog();
dog1.Name = "Max";
Console.WriteLine(dog1.Name);

public class Dog
{
    public string Name { get; set; }
}

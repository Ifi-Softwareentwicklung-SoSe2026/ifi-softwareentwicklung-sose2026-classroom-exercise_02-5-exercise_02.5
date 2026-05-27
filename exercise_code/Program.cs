namespace CampusLeihsystem;

public static class Program
{
    public static void Main()
    {
        var buch = new Buch("Clean Code", 1001, "Robert C. Martin");
        var laptop = new Laptop("ThinkPad T14", 2001, "B-201");

        ICampusObjekt[] campusObjekte = [buch, laptop];

        foreach (var item in campusObjekte)
        {
            Console.WriteLine(item.GetStatusBericht());
        }

        Console.WriteLine($"Buch kleiner als Laptop? {buch.IstKleinerAls(laptop)}");
        Console.WriteLine($"Laptop vergleichen mit Buch: {laptop.VergleicheMit(buch)}");
    }
}

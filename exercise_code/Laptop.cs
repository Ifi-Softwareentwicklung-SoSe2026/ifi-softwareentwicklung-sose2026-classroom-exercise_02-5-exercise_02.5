namespace CampusLeihsystem;

public class Laptop : Leihobjekt
{
    public string RaumNummer { get; }

    public Laptop(string name, uint inventarNummer, string raumNummer)
        : base(name, inventarNummer)
    {
        RaumNummer = raumNummer;
    }

    public override string GetStatusBericht()
    {
        return $"Laptop {Name} (Raum {RaumNummer})";
    }
}

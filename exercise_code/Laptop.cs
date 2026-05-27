namespace CampusLeihsystem;

public class Laptop : Leihobjekt, IAusleihbar
{
    public string RaumNummer { get; }

    public bool IstVerfuegbar { get; private set; }

    public Laptop(string name, uint inventarNummer, string raumNummer)
        : base(name, inventarNummer)
    {
        RaumNummer = raumNummer;
        IstVerfuegbar = true;
    }

    public override string GetStatusBericht()
    {
        return $"Laptop {Name} (Raum {RaumNummer})";
    }

    public void Ausleihen(string nutzer)
    {
        if (IstVerfuegbar)
        {
            IstVerfuegbar = false;
            Console.WriteLine($"{Name} wurde von {nutzer} ausgeliehen.");
        }
        else
        {
            Console.WriteLine($"{Name} ist bereits ausgeliehen.");
        }
    }

    public void Zurueckgeben()
    {
        if (!IstVerfuegbar)
        {
            IstVerfuegbar = true;
            Console.WriteLine($"{Name} wurde zurückgegeben.");
        }
        else
        {
            Console.WriteLine($"{Name} war nicht ausgeliehen.");
        }
    }
}

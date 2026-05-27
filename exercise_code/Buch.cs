namespace CampusLeihsystem;

public class Buch : Leihobjekt, IAusleihbar
{
    public string Autor { get; }

    public bool IstVerfuegbar { get; private set; }

    public Buch(string name, uint inventarNummer, string autor)
        : base(name, inventarNummer)
    {
        Autor = autor;
        IstVerfuegbar = true;
    }

    public override string GetStatusBericht()
    {
        return $"Buch {Name} von {Autor}";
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

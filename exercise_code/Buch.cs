namespace CampusLeihsystem;

public class Buch : Leihobjekt
{
    public string Autor { get; }

    public Buch(string name, uint inventarNummer, string autor)
        : base(name, inventarNummer)
    {
        Autor = autor;
    }

    public override string GetStatusBericht()
    {
        return $"Buch {Name} von {Autor}";
    }
}

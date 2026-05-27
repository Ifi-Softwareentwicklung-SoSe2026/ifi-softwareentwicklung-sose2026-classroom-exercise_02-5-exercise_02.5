namespace CampusLeihsystem;

public abstract class Leihobjekt : ICampusObjekt, IVergleichbar<Leihobjekt>
{
    public string Name { get; protected set; }
    public uint InventarNummer { get; protected set; }

    protected Leihobjekt(string name, uint inventarNummer)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name darf nicht leer sein.", nameof(name));
        if (inventarNummer == 0)
            throw new ArgumentException("Inventarnummer muss größer als 0 sein.", nameof(inventarNummer));

        Name = name;
        InventarNummer = inventarNummer;
    }

    public abstract string GetStatusBericht();

    public int VergleicheMit(Leihobjekt anderer)
    {
        if (anderer == null) throw new ArgumentNullException(nameof(anderer));
        return InventarNummer.CompareTo(anderer.InventarNummer);
    }

    public bool IstGroesserAls(Leihobjekt anderer)
    {
        return VergleicheMit(anderer) > 0;
    }

    public bool IstKleinerAls(Leihobjekt anderer)
    {
        return VergleicheMit(anderer) < 0;
    }
}

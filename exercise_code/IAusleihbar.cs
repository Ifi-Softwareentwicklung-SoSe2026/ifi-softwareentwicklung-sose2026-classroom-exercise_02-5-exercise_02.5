namespace CampusLeihsystem;

public interface IAusleihbar
{
    bool IstVerfuegbar { get; }
    void Ausleihen(string nutzer);
    void Zurueckgeben();
}

namespace CombatGame.Domain.ValueObjects;

public class Cooldown
{
    public int Duree { get; }
    public int ToursRestants { get; private set; }
    public bool EstPret => ToursRestants == 0;

    public Cooldown(int duree)
    {
        if (duree < 0) throw new ArgumentException();
        Duree = duree;
    }

    public void Declancher() => ToursRestants = Duree;
    public void Tick() => ToursRestants = Math.Max(0, ToursRestants - 1);
}
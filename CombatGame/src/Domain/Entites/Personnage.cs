namespace CombatGame.Domain.Entites;

public abstract class Personnage
{
    public string Nom { get; }
    public int PvMax { get; }
    public int PvActuel { get; private set; }
    public int Attaque { get; }
    public int Armure { get; }
    public bool EstMort => PvActuel <= 0;

    protected Personnage(string nom, int pvMax, int attaque, int armure)
    {
        if (pvMax <= 0) throw new ArgumentException("Le personnage doit avoir au moins 1 PV");
        Nom = nom;
        PvMax = pvMax;
        PvActuel = pvMax;
        Attaque = attaque;
        Armure = armure;
    }

    public void SubirDegats(int degats)
    {
        if (degats <= 0) throw new ArgumentException("Les dégâts doivent être positifs");
        PvActuel = Math.Max(0, PvActuel - degats);
    }

    public void Soigner(int soins)
    {
        if (soins <= 0) throw new ArgumentException("Les soins doivent être positifs");
        PvActuel = Math.Min(PvMax, PvActuel + soins);
    }
}
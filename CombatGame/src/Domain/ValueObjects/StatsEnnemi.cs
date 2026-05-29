namespace CombatGame.Domain.ValueObjects;

public record StatsEnnemi(int PvMax, int Attaque, int Armue)
{
    public StatsEnnemi Moduler(Difficulte difficulte) =>
        difficulte switch
        {
            Difficulte.Facile => this with
            {
                PvMax = (int)(PvMax * 0.8), Attaque = (int)(Attaque * 0.8), Armue = (int)(Armue * 0.8)
            },
            Difficulte.Normal => this,
            Difficulte.Difficile => this with
            {
                PvMax = (int)(PvMax * 1.2), Attaque = (int)(Attaque * 1.2), Armue = (int)(Armue * 1.2)
            },
            _ => throw new ArgumentOutOfRangeException(nameof(difficulte), difficulte, null)
        };
}

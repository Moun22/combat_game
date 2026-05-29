using CombatGame.Domain.Entites;

namespace CombatGame.Domain.ValueObjects;

public record CombatResult(
    Personnage Acteur,
    Personnage Cible,
    string Action,
    int Degats,
    int Soin,
    string Message)
{
    public static CombatResult Attaque(Personnage acteur, Personnage cible, string nom, int degat)
        => new(acteur, cible, nom, degat, 0, $"{acteur.Nom} → {nom} sur {cible.Nom} : {degat} dégâts.");

    public static CombatResult Competence(Personnage acteur, Personnage cible, string nom, int degat)
        => new(acteur, cible, nom, degat, 0, $"{acteur.Nom} déclenche {nom} sur {cible.Nom} : {degat} dégâts.");

    public static CombatResult Soins(Personnage acteur, string nom, int soin)
        => new(acteur, null, nom, 0, soin, $"{acteur.Nom} se soigne (+{soin} PV).");
}
namespace CombatGame.Domain.Services;

public class CalculateurDegats
{
    private static readonly int DegatsMinimum = 1;

    // pour les attaques scalé : (attaque - armure) * multiplicateur
    public static int Physique(int attaque, int armure, double multiplicateur = 1.0)
        => Math.Max(DegatsMinimum, (int)((attaque - armure) * multiplicateur));

    // pour les attaques magiques : dégâts_fixes - (armure × facteur_armure)
    public static int Magique(int degatsFixes, int armure, double facteurArmure)
        => Math.Max(DegatsMinimum, (int)(degatsFixes - (armure * facteurArmure)));
}
using CombatGame.Domain.Entites;
using CombatGame.Domain.Services;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public class EclairAction : ICombatAction
{
    private const int DegatsFixes = 25;
    private const double FacteurArmure = 0.5;
    private const int DurreCooldown = 3;
    private readonly Cooldown _cooldown = new Cooldown(DurreCooldown);

    public String Nom => "Eclair";
    public bool PeutExecuter(Personnage acteur) => _cooldown.EstPret;

    public CombatResult Executer(Personnage acteur, Personnage cible)
    {
        var degats = CalculateurDegats.Magique(DegatsFixes, cible.Armure, FacteurArmure);
        cible.SubirDegats(degats);
        _cooldown.Declancher();
        return CombatResult.Competence(acteur, cible, Nom, degats);
    }

    public void TickFinDeTour()
    {
        _cooldown.Tick();
    }
}
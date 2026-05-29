using CombatGame.Domain.Entites;
using CombatGame.Domain.Services;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public class FrappeLourdeAction : ICombatAction
{
    private const double Multiplicateur = 1.5;
    private const int DurreCooldown = 2;
    private readonly Cooldown _cooldown = new Cooldown(DurreCooldown);

    public string Nom => "Frappe Lourde";
    public bool PeutExecuter(Personnage acteur) => _cooldown.EstPret;

    public CombatResult Executer(Personnage acteur, Personnage cible)
    {
        var degats = CalculateurDegats.Physique(acteur.Attaque, cible.Armure, Multiplicateur);
        cible.SubirDegats(degats);
        _cooldown.Declancher();
        return CombatResult.Competence(acteur, cible, Nom, degats);
    }

    public void TickFinDeTour()
    {
        _cooldown.Tick();
    }
}
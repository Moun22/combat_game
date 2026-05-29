using CombatGame.Domain.Entites;
using CombatGame.Domain.Services;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public class CoupCritiqueAction : ICombatAction
{
    private const double ChanceCritique = 0.30;
    private const double Multiplicateur = 2.0;
    private const int DurreCooldown = 2;
    private readonly Cooldown _cooldown = new Cooldown(DurreCooldown);
    private readonly Random _rng;

    public CoupCritiqueAction(Random rng) => this._rng = rng;
    public string Nom => "Coup Critique";
    public bool PeutExecuter(Personnage acteur) => _cooldown.EstPret;
    
    public CombatResult Executer(Personnage acteur, Personnage cible)
    {
        var degatsBase = CalculateurDegats.Physique(acteur.Attaque, cible.Armure);
        var estCritique = _rng.NextDouble() < ChanceCritique;
        var degatsFinaux = estCritique ? (int)(degatsBase * Multiplicateur) : degatsBase;
        
        cible.SubirDegats(degatsFinaux);
        _cooldown.Declancher();
        return CombatResult.Competence(acteur, cible, Nom, degatsFinaux);
    }
    public void TickFinDeTour()
    {
        _cooldown.Tick();
    }
}
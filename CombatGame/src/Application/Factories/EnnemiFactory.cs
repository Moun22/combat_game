using CombatGame.Application.Actions;
using CombatGame.Application.Ai;
using CombatGame.Domain.Entites;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Factories;

public class EnnemiFactory
{
    private readonly Random _random;
    private readonly Dictionary<string, EnnemiBlueprint> _ennemis;

    public EnnemiFactory()
    {
        _random = new();
        _ennemis = new()
        {
            ["madara"] = new("Madara Uchiha", new StatsEnnemi(PvMax: 40, Attaque: 8, Armue: 10),
                () => new IaAttaqueSimple(),
                () => new ICombatAction[] { new AttaqueBasiqueAction() }),

            ["meruem"] = new("Meruem", new StatsEnnemi(PvMax: 50, Attaque: 10, Armue: 12),
                () => new IaAleatoire(_random),
                () => new ICombatAction[] { new AttaqueBasiqueAction() }),

            ["beerus"] = new("Beerus", new StatsEnnemi(PvMax: 200, Attaque: 25, Armue: 15),
                () => new IaAleatoire(_random),
                () => new ICombatAction[] { new AttaqueBasiqueAction(), new FrappeLourdeAction() }),
        };
    }

    public Ennemi CreateEnnemi(string id, Difficulte difficulte)
    {
        var blueprint = _ennemis[id];
        var stats = blueprint.Stats.Moduler(difficulte);
        return new Ennemi(blueprint.Nom, stats.PvMax, stats.Attaque, stats.Armue, blueprint.CreerAi(),
            blueprint.CreerActions());
    }

    public List<Ennemi> CreateVaque(int numero) => numero switch
    {
        1 => new() { CreateEnnemi("madara", Difficulte.Facile) },
        2 => new() { CreateEnnemi("meruem", Difficulte.Normal), CreateEnnemi("meruem", Difficulte.Normal) },
        3 => new() { CreateEnnemi("beerus", Difficulte.Difficile) },
        _ => throw new ArgumentOutOfRangeException(nameof(numero), "Numéro de vague invalide.")
    };
}
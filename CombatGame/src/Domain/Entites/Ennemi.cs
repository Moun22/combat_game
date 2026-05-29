using CombatGame.Application.Actions;
using CombatGame.Application.Ai;

namespace CombatGame.Domain.Entites;

public class Ennemi : Personnage
{
    public IEnnemiAi Ai { get; } 
    public IReadOnlyList<ICombatAction> Actions { get; }

    public Ennemi(string nom, int pvMax, int attaque, int armure, IEnnemiAi ai, IEnumerable<ICombatAction> actions) :
        base(nom, pvMax, attaque, armure)
    {
        Ai = ai;
        Actions = actions.ToList();
    }
}
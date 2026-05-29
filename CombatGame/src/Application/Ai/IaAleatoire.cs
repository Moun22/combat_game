using CombatGame.Application.Actions;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Ai;

public class IaAleatoire : IEnnemiAi
{
    private readonly Random _random;
    public IaAleatoire(Random random) => this._random = random;
    
    // une IA qui choisit alléatoirmeent une action aprés avoir récupérer les actions dispos
    public ICombatAction ChoisirAction(Ennemi ennemi, Personnage personnage)
    {
        var actionsDisponibles = ennemi.Actions.Where(a => a.PeutExecuter(personnage)).ToList();
        return actionsDisponibles[_random.Next(actionsDisponibles.Count)];
    }
}
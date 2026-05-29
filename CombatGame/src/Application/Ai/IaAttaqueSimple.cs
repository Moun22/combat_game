using CombatGame.Application.Actions;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Ai;

public class IaAttaqueSimple : IEnnemiAi
{
    public ICombatAction ChoisirAction(Ennemi ennemi, Personnage _) => ennemi.Actions[0];
}
using CombatGame.Application.Actions;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Ai;

public interface IEnnemiAi
{
    ICombatAction ChoisirAction(Ennemi ennemi, Personnage personnage);
}
using CombatGame.Domain.Entites;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public interface ICombatAction
{
    String Nom { get; }
    bool PeutExecuter(Personnage acteur);
    CombatResult Executer(Personnage acteur, Personnage cible);
    void TickFinDeTour();
}
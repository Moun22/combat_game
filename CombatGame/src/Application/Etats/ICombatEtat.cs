using CombatGame.Application.Combats;

namespace CombatGame.Application.Etats;

public interface ICombatEtat
{
    void Entrer(CombatSession session);
    void Executer(CombatSession session);
}
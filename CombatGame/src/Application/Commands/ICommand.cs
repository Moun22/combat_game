using CombatGame.Application.Combats;

namespace CombatGame.Application.Commands;

public interface ICommand
{
    void Execute(CombatSession session);
}
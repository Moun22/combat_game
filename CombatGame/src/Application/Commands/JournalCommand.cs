using CombatGame.Application.Combats;
using CombatGame.Infrastructure.Console;

namespace CombatGame.Application.Commands;

public class JournalCommand : ICommand
{
    private readonly JournalCombatObserver _journal;
    
    public JournalCommand(JournalCombatObserver journal) => this._journal = journal;

    public void Execute(CombatSession _) => _journal.Afficher();
}
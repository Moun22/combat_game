using CombatGame.Application.Events;

namespace CombatGame.Infrastructure.Console;

public class JournalCombatObserver : ICombatObserver
{
    private const int MaxJournal = 20;
    private readonly Queue<string> entries = new();

    public void Notify(CombatEvent combatEvent)
    {
        var ligne = Formater(combatEvent);
        if (ligne is null)
        {
            return;
        }

        entries.Enqueue(ligne);
        if (entries.Count > MaxJournal)
        {
            entries.Dequeue();
        }
    }

    public void Afficher()
    {
        System.Console.WriteLine("--- Journal de Combat ---");
        foreach (var entry in entries)
        {
            System.Console.WriteLine(entry);
        }
    }

    private static string? Formater(CombatEvent e) => e switch
    {
        ActionExecutee actionExecutee => actionExecutee.Result.Message,
        PersonnageVaincu personnageVaincu => $"{personnageVaincu.Cible.Nom} est vaincu",
        _ => null
    };
}
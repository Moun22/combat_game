using CombatGame.Application.Combats;
using CombatGame.Application.Commands;
using CombatGame.Domain.Entites;

namespace CombatGame.Infrastructure.Console;

public class MenuConsole : IMenuJoueur
{
    private readonly JournalCombatObserver _journal;
    private const int MinAction = 1;
    private const int MaxAction = 4;

    public MenuConsole(JournalCombatObserver journal) => this._journal = journal;


    public ICommand LireCommande(CombatSession session)
    {
        AfficherMenu(session);
        var choix = LireEntier(MinAction, MaxAction);
        var ennemi = ChoisirCible(session.Ennemis);

        return choix switch
        {
            1 => new AttaquerCommand(ennemi),
            2 => new CompetanceCommand(ennemi),
            3 => new SoinCommand(),
            4 => new JournalCommand(_journal),
            _ => throw new InvalidOperationException(
                $"Choix invalide. Veuillez choisir entre {MinAction} et {MaxAction}.")
        };
    }

    // plus de 20 lignes pour suivre l'exmeple de l'affichage 
    private static void AfficherMenu(CombatSession session)
    {
        System.Console.WriteLine("══════════════════════════════════════════");
        System.Console.WriteLine($"  VAGUE {session.Vague}/{session.NbVagues} — Tour du joueur");
        System.Console.WriteLine("══════════════════════════════════════════");
        System.Console.WriteLine(
            $"  Héros : {session.Hero.Nom} ({session.Hero.Classe})    PV : {session.Hero.PvActuel}/{session.Hero.PvMax}");
        System.Console.WriteLine();
        System.Console.WriteLine("  Ennemis :");
        for (var i = 0; i < session.Ennemis.Count; i++)
        {
            var e = session.Ennemis[i];
            var etat = e.EstMort ? "[mort]" : $"PV : {e.PvActuel}/{e.PvMax}";
            System.Console.WriteLine($"    [{i + 1}] {e.Nom,-20} {etat}");
        }

        System.Console.WriteLine();
        System.Console.WriteLine("  Actions :");
        System.Console.WriteLine("    1. Attaque de base");
        System.Console.WriteLine($"    2. {session.Hero.Competence.Nom}");
        System.Console.WriteLine("    3. Se soigner");
        System.Console.WriteLine("    4. Journal");
        System.Console.Write("  Votre choix : ");
    }
    
    private static int LireEntier(int min, int max)
    {
        while (true)
        {
            var input = System.Console.ReadLine();
            if (int.TryParse(input, out var choix) && choix >= min && choix <= max)
            {
                return choix;
            }

            System.Console.Write($"Choix invalide. Veuillez entrer un nombre entre {min} et {max} : ");
        }
    }

    private static Ennemi ChoisirCible(List<Ennemi> ennemis)
    {
        var vivants = ennemis.Where(e => !e.EstMort).ToList();
        if (vivants.Count == 1)
        {
            return vivants[0];
        }

        System.Console.Write("  Choisissez une cible énnemi : ");
        var i = LireEntier(1, vivants.Count);
        return vivants[i - 1];
    }
}
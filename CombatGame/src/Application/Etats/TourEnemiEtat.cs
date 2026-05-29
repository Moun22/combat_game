using CombatGame.Application.Combats;
using CombatGame.Application.Events;

namespace CombatGame.Application.Etats;

public class TourEnemiEtat : ICombatEtat
{
    public void Entrer(CombatSession session)
    {
        Console.WriteLine("C'est au tour de l'ennemi !");
    }

    public void Executer(CombatSession session)
    {
        foreach (var ennemi in session.Ennemis.Where(e => !e.EstMort))
        {
            var action = ennemi.Ai.ChoisirAction(ennemi, session.Hero);
            var resultat = action.Executer(ennemi, session.Hero);
            session.Publisher.Publish(new ActionExecutee(resultat));
            if (session.Hero.EstMort)
            {
                session.ChangerEtat(new DefaiteEtat());
                return;
            }
        }

        foreach (var a in session.Hero.Actions)
        {
            a.TickFinDeTour();
        }

        session.ChangerEtat(new TourJoueurEtat());
    }
}
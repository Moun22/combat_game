using CombatGame.Application.Combats;
using CombatGame.Application.Events;

namespace CombatGame.Application.Etats;

public class TourJoueurEtat : ICombatEtat
{
    public void Entrer(CombatSession session) =>
        session.Publisher.Publish(new TourJoueurCommence(session.Hero, session.Vague));

    public void Executer(CombatSession session)
    {
        var commande = session.Menu.LireCommande(session);
        commande.Execute(session);
        if (session.Ennemis.All(ennemi => ennemi.EstMort))
        {
            session.ChangerEtat(session.Vague >= session.NbVagues
                ? new VictoireEtat()
                : new EntreVagueEtat());
        }
        else
        {
            session.ChangerEtat(new TourEnemiEtat());
        }
    }
}
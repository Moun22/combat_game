using CombatGame.Application.Combats;
using CombatGame.Application.Events;
using CombatGame.Application.Factories;

namespace CombatGame.Application.Etats;

public class EntreVagueEtat : ICombatEtat
{
    private const double Restauration = 0.20;
    private readonly EnnemiFactory _ennemiFactory = new();

    public void Entrer(CombatSession session)
    {
        if (session.Vague >= 1)
        {
            //Celling c'est pour arrondire vers le haut   
            var soin = (int)Math.Ceiling(session.Hero.PvMax * Restauration);
            session.Hero.Soigner(soin);
        }

        session.DefinirVague(session.Vague + 1, _ennemiFactory.CreateVaque(session.Vague + 1));
        session.Publisher.Publish(new VagueCommencee(session.Vague));
    }

    public void Executer(CombatSession session) => session.ChangerEtat(new TourJoueurEtat());
}
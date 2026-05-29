using CombatGame.Application.Combats;
using CombatGame.Application.Events;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Commands;

public class CompetanceCommand : ICommand
{
    private readonly Ennemi _ennemi;

    public CompetanceCommand(Ennemi ennemi) => this._ennemi = ennemi;

    public void Execute(CombatSession session)
    {
        var competance = session.Hero.Competence;
        if (!competance.PeutExecuter(session.Hero))
        {
            session.Publisher.Publish(new ActionRefusee(competance.Nom, "en cooldown"));
            return;
        }

        var resultat = competance.Executer(session.Hero, _ennemi);
        session.Publisher.Publish(new ActionExecutee(resultat));
    }
}
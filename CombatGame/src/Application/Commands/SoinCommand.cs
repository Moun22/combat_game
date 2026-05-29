using CombatGame.Application.Combats;
using CombatGame.Application.Events;

namespace CombatGame.Application.Commands;

public class SoinCommand : ICommand
{
    public void Execute(CombatSession session)
    {
        var soin = session.Hero.Soin;
        if(!soin.PeutExecuter(session.Hero))
        {
            session.Publisher.Publish(new ActionRefusee(soin.Nom,"Plus de soins"));
            return;
        }
        var resultat = soin.Executer(session.Hero, session.Hero);
        session.Publisher.Publish(new ActionExecutee(resultat));
    }
}
using CombatGame.Application.Actions;
using CombatGame.Application.Combats;
using CombatGame.Application.Events;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Commands;

public class AttaquerCommand : ICommand
{
    private readonly Ennemi _ennemi;

    public AttaquerCommand(Ennemi ennemi) => this._ennemi = ennemi;

    public void Execute(CombatSession session)
    {
        var action = session.Hero.Actions.OfType<AttaqueBasiqueAction>().First();
        var resultat = action.Executer(session.Hero, _ennemi);
        session.Publisher.Publish(new ActionExecutee(resultat));
    }
}
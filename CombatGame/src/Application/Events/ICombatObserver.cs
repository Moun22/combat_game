namespace CombatGame.Application.Events;

public interface ICombatObserver
{
    void Notify(CombatEvent combatEvent);
}
namespace CombatGame.Application.Events;

public interface ICombatEventPublisher
{
    void Subscribe(ICombatObserver observer);
    void Publish(CombatEvent combatEvent);
}
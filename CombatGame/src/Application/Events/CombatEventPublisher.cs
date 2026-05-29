namespace CombatGame.Application.Events;

public class CombatEventPublisher : ICombatEventPublisher
{
    private readonly List<ICombatObserver> _observers = new();

    public void Subscribe(ICombatObserver observer) => _observers.Add(observer);

    public void Publish(CombatEvent combatEvent)
    {
        foreach (var observer in _observers)
        {
            observer.Notify(combatEvent);
        }
    }
}
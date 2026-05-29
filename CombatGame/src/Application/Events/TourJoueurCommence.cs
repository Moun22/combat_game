using CombatGame.Domain.Entites;

namespace CombatGame.Application.Events;

public record TourJoueurCommence(Hero hero, int Vague): CombatEvent;
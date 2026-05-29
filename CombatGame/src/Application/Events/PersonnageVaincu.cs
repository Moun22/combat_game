using CombatGame.Domain.Entites;

namespace CombatGame.Application.Events;

public record PersonnageVaincu(Personnage Cible) : CombatEvent;
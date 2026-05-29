using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Events;

public record ActionExecutee(CombatResult Result) : CombatEvent;
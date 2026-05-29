namespace CombatGame.Application.Events;

public record ActionRefusee(string NomAction, string Raison) : CombatEvent;
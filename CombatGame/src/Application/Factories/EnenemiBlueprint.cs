using CombatGame.Application.Actions;
using CombatGame.Application.Ai;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Factories;

public record EnnemiBlueprint(
    string Nom,
    StatsEnnemi Stats,
    Func<IEnnemiAi> CreerAi,
    Func<IReadOnlyList<ICombatAction>> CreerActions);
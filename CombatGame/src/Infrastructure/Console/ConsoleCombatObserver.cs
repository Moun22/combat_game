using CombatGame.Application.Events;

namespace CombatGame.Infrastructure.Console;

public class ConsoleCombatObserver : ICombatObserver
{
    public void Notify(CombatEvent combatEvent)
    {
        switch (combatEvent)
        {
            case ActionExecutee actionExecutee:
                System.Console.WriteLine(actionExecutee.Result.Message);
                break;
            case ActionRefusee actionRefuse:
                System.Console.WriteLine($"[!] {actionRefuse.NomAction} : {actionRefuse.Raison}");
                break;
            case VagueCommencee vagueCommencee:
                System.Console.WriteLine($"\n══ VAGUE {vagueCommencee.Numero} ══\n");
                break;
        }
    }
}
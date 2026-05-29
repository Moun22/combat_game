using CombatGame.Domain.Entites;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public class SoinAction : ICombatAction
{
    private const int QuantiteSoin = 25;
    private const int UsageMax = 2;
    private int usage;

    public string Nom => "Soin";
    public bool PeutExecuter(Personnage acteur) => usage < UsageMax;

    public CombatResult Executer(Personnage acteur, Personnage cible)
    {
        acteur.Soigner(QuantiteSoin);
        usage++;
        return CombatResult.Soins(acteur, Nom, QuantiteSoin);
    }
    
    public void TickFinDeTour()
    {
    }
}
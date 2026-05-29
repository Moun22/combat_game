using CombatGame.Application.Actions;
using CombatGame.Domain.Enums;

namespace CombatGame.Domain.Entites;

public class Hero : Personnage
{
    public HeroClasse Classe { get; }
    public ICombatAction AttaqueBasique { get; }
    public ICombatAction Competence { get; }
    public ICombatAction  Soin { get; }
    public  IReadOnlyList<ICombatAction> Actions { get; }

    public Hero(string nom, HeroClasse classe, int pvMax, int attaque, int armure, ICombatAction competence) :
        base(nom, pvMax, attaque, armure)
    {
        Classe = classe;
        AttaqueBasique = new AttaqueBasiqueAction();
        Competence = competence;
        Soin = new SoinAction();
        Actions = new ICombatAction[] { AttaqueBasique, Competence, Soin };
    }
}
using CombatGame.Domain.Entites;
using CombatGame.Domain.Services;
using CombatGame.Domain.ValueObjects;

namespace CombatGame.Application.Actions;

public class AttaqueBasiqueAction : ICombatAction
{
    public String Nom => "Attaque Basique";
    public bool PeutExecuter(Personnage acteur) => true;

    public CombatResult Executer(Personnage acteur, Personnage cible)
    {
        var degats = CalculateurDegats.Physique(acteur.Attaque, cible.Armure);
        cible.SubirDegats(degats);
        return CombatResult.Attaque(acteur, cible, Nom, degats);
    }

    public void TickFinDeTour()
    {
    }
}
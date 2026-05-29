using CombatGame.Application.Combats;

namespace CombatGame.Application.Etats;

public class VictoireEtat : ICombatEtat
{
    public void Entrer(CombatSession session) => System.Console.WriteLine($"Victoire : {session.Hero.Nom} ");
    public void Executer(CombatSession session) => session.Terminer();
}
using CombatGame.Application.Combats;

namespace CombatGame.Application.Etats;

public class DefaiteEtat : ICombatEtat
{
    public void Entrer(CombatSession session) => System.Console.WriteLine($"Defaite : {session.Hero.Nom} ");
    public void Executer(CombatSession session) => session.Terminer();
}
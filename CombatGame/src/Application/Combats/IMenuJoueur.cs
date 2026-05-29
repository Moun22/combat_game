using CombatGame.Application.Commands;

namespace CombatGame.Application.Combats;

public interface IMenuJoueur
{
    ICommand LireCommande(CombatSession  session); 
}
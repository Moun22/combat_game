using CombatGame.Application.Actions;
using CombatGame.Domain.Entites;
using CombatGame.Domain.Enums;

namespace CombatGame.Application.Factories;

public class HeroFactory
{
    private readonly Dictionary<HeroClasse, Func<string, Hero>> _heros;

    public HeroFactory()
    {
        _heros = new()
        {
            [HeroClasse.Guerrier] = nom => new Hero(nom, HeroClasse.Guerrier, pvMax: 120, attaque: 18, armure: 30,
                competence: new FrappeLourdeAction()),
            
            [HeroClasse.Mage] = nom => new Hero(nom, HeroClasse.Mage, pvMax: 80, attaque: 12, armure: 50,
                competence: new EclairAction()),
            
            [HeroClasse.Voleur] = nom => new Hero(nom, HeroClasse.Voleur, pvMax: 90, attaque: 14, armure: 50,
                competence: new CoupCritiqueAction(new Random())),
        };
    }
    
    public Hero CreateHero(string nom, HeroClasse classe) => _heros[classe](nom);
}
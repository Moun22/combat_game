using CombatGame.Domain.Enums;

namespace CombatGame.Infrastructure.Console;

public class HeroConsole
{
    public static string DemanderNom()
    {
        System.Console.Write("Donnez le nom du héros: ");
        var nom = System.Console.ReadLine();
        while (string.IsNullOrWhiteSpace(nom))
        {
            System.Console.Write("Le nom ne peut pas être vide. Veuillez entrer un nom valide: ");
            nom = System.Console.ReadLine();
        }

        return nom;
    }

    public static HeroClasse DemanderClasse()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("Choisissez la classe du héros:");
        System.Console.WriteLine("  1. Guerrier (120 PV, Frappe lourde)");
        System.Console.WriteLine("  2. Mage     ( 80 PV, Éclair)");
        System.Console.WriteLine("  3. Voleur   ( 90 PV, Coup critique)");
        var classe = LireClasse();
        return classe;
    }

    private static HeroClasse LireClasse()
    {
        while (true)
        {
            System.Console.Write("Votre choix (1-3): ");
            var input = System.Console.ReadLine();
            switch (input)
            {
                case "1": return HeroClasse.Guerrier;
                case "2": return HeroClasse.Mage;
                case "3": return HeroClasse.Voleur;
                default:
                    System.Console.WriteLine("Choix invalide. Veuillez entrer 1, 2 ou 3.");
                    break;
            }
        }
    }
    
    public static (string nom, HeroClasse classe) Demander()
    {
        var nom = DemanderNom();
        var classe = DemanderClasse();
        return (nom, classe);
    }
}
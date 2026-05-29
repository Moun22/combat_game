using CombatGame.Application.Etats;
using CombatGame.Application.Events;
using CombatGame.Domain.Entites;

namespace CombatGame.Application.Combats;

public class CombatSession
{
    public Hero Hero { get; private set; }
    public List<Ennemi> Ennemis { get; private set; } = new();
    public int Vague { get; private set; }
    public int NbVagues { get; }
    public bool EstTermine { get; private set; }
    public IMenuJoueur Menu { get; set; }
    private readonly ICombatEventPublisher _eventPublisher;
    private ICombatEtat etat;

    public CombatSession(Hero hero, int nbVagues, ICombatEventPublisher eventPublisher, IMenuJoueur menu)
    {
        Hero = hero;
        NbVagues = nbVagues;
        this._eventPublisher = eventPublisher;
        Menu = menu;
        etat = new EntreVagueEtat();
    }

    public void Commencer()
    {
        while (!EstTermine)
        {
            etat.Entrer(this);
            etat.Executer(this);
        }
    }

    public void DefinirVague(int vague, List<Ennemi> ennemis)
    {
        Vague = vague;
        Ennemis = ennemis;
    }

    public void ChangerEtat(ICombatEtat nouvelEtat) => etat = nouvelEtat;
    public void Terminer() => EstTermine = true;
    public ICombatEventPublisher Publisher => _eventPublisher;
}
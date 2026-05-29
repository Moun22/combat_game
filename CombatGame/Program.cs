using CombatGame.Application.Combats;
using CombatGame.Application.Events;
using CombatGame.Application.Factories;
using CombatGame.Infrastructure.Console;

var publisher = new CombatEventPublisher();
var journal = new JournalCombatObserver();
publisher.Subscribe(new ConsoleCombatObserver());
publisher.Subscribe(journal);

var (nom,classes) = HeroConsole.Demander();
var heros = new HeroFactory().CreateHero(nom, classes);

var menu = new MenuConsole(journal);
var session = new CombatSession(heros, nbVagues: 3, publisher, menu);
session.Commencer();
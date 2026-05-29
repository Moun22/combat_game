# CombatGame — TP Jeu de combat tour par tour

Jeu de rôle en console : un héros affronte 3 vagues d'ennemis tour par tour
jusqu'à la victoire ou la défaite. Projet C#, application console.

## Installation

Prérequis : .NET 10 SDK (ou .NET 8+ minimum)

```bash

cd CombatGame
dotnet run
```

## Règles du jeu

### Démarrage
1. Saisir le nom du héros
2. Choisir une classe parmi 3 :

| Classe | PV | Attaque | Compétence spéciale |
|---|---|---|---|
| Guerrier | 120 | 18 | Frappe Lourde — dégâts × 1.5, cooldown 2 tours |
| Mage | 80 | 12 | Éclair — 25 dégâts magiques, ignore 50% armure, cooldown 3 tours |
| Voleur | 90 | 14 | Coup Critique — 30% chance × 2, cooldown 2 tours |

### Déroulement
- **Vague 1** : Madara Uchiha (ennemi faible, difficulté Facile)
- **Vague 2** : 2 × Meruem (difficulté Normal)
- **Vague 3** : Beerus (boss, difficulté Difficile)
- Entre vagues : +20% PV max (arrondi supérieur)

### Tour du joueur
1. Attaque de base
2. Compétence de classe (si cooldown prêt)
3. Se soigner (+25 PV, 2 utilisations max par combat)
4. Afficher le journal

### Conditions de fin
- **Victoire** : tous les ennemis de la vague 3 sont vaincus
- **Défaite** : PV du héros ≤ 0

## Architecture

```
CombatGame/
├── Program.cs                       # composition root
└── src/
    ├── Domain/                      # entités métier, aucune dépendance
    │   ├── Entites/                 # Personnage, Hero, Ennemi
    │   ├── ValueObjects/            # Cooldown, CombatResult, StatsEnnemi, Difficulte
    │   ├── Enums/                   # HeroClasse
    │   └── Services/                # CalculateurDegats (formules pures)
    ├── Application/                 # orchestration, interfaces (ports)
    │   ├── Combats/                 # CombatSession, IMenuJoueur
    │   ├── Actions/                 # Strategy : ICombatAction + implémentations
    │   ├── Ai/                      # Strategy : IEnnemiAi + implémentations
    │   ├── Etats/                   # State : ICombatEtat + 5 états
    │   ├── Commands/                # Command : ICommand + 4 commandes
    │   ├── Factories/               # Factory : HeroFactory, EnnemiFactory + Blueprint
    │   └── Events/                  # Observer : events, publisher, ICombatObserver
    └── Infrastructure/              # adaptateurs concrets
        └── Console/                 # MenuConsole, observers, ConsoleHeroSelector
```

### Règle de dépendances

```
Domain ◄── Application ◄── Infrastructure
                                  ▲
                                  │
                                Program.cs (wiring)
```

- **Domain** : ne référence aucun autre projet
- **Application** : référence Domain uniquement (définit les ports comme interfaces)
- **Infrastructure** : référence Domain + Application (implémente les ports)
- **Program.cs** : assemble tout (seul endroit avec des `new` concrets)

## Design Patterns implémentés

| Pattern | Classes / interfaces | Rôle dans le jeu                                                                                        |
|---|---|---------------------------------------------------------------------------------------------------------|
| **Strategy** | `ICombatAction` + `AttaqueBasiqueAction`, `FrappeLourdeAction`, `EclairAction`, `CoupCritiqueAction`, `SoinAction` | Chaque action de combat est un algorithme interchangeable avec sa propre formule et son propre cooldown |
| **Strategy (IA)** | `IEnnemiAi` + `IaAttaqueSimple`, `IaAleatoire` | Comportement de l'IA ennemi interchangeable (déterministe ou aléatoire)                                 |
| **State** | `ICombatEtat` + `EntreVagueEtat`, `TourJoueurEtat`, `TourEnemiEtat`, `VictoireEtat`, `DefaiteEtat` ; contexte `CombatSession` | Le flux du combat est une machine à états, chaque état sait sa logique et sa transition                 |
| **Factory** | `HeroFactory`, `EnnemiFactory` + `EnnemiBlueprint` | Centralise la création des héros (par classe) et des vagues d'ennemis (par numéro et difficulté)        |
| **Command** | `ICommand` + `AttaquerCommand`, `CompetanceCommand`, `SoinCommand`, `JournalCommand` ; invoker `MenuConsole` | Découple la saisie clavier du métier, chaque entrée menu = un objet exécutable                          |
| **Observer** | `ICombatEventPublisher` + `CombatEventPublisher` ; `ICombatObserver` + `ConsoleCombatObserver`, `JournalCombatObserver` ; events `ActionExecutee`, `ActionRefusee`, `VagueCommencee`, etc. | Le domaine publie ce qui se passe ; console et journal s'abonnent sans coupler le métier à l'UI         |

## Choix techniques notables

### Factory avec registre par dictionnaire (et non hiérarchie + Activator)

Pour `HeroFactory` et `EnnemiFactory`, j'ai utilisé un `Dictionary<TKey, Func<...>>` plutôt qu'une hiérarchie de classes filles instanciées via `Activator.CreateInstance`. Raisons :

- **Type-safety compile-time** : un typo dans une clé enum = erreur de compilation, pas un crash runtime
- **Refactor-friendly** : renommer une classe propage automatiquement (l'IDE suit les références typées, pas les chaînes)
- **Injection de dépendances native** : chaque entrée peut recevoir ses propres deps (le Voleur reçoit `Random` pour son coup critique)
- **Évite l'héritage anémique** : pas de classes filles vides qui héritent juste pour porter des constantes différentes

### Blueprint pour la scalabilité des ennemis

Le record `EnnemiBlueprint` sépare **"quel type d'ennemi"** de **"à quelle difficulté"**. Ajouter un nouveau type = ajouter une ligne dans le dictionnaire de la factory. Ajouter une difficulté = ajouter un case dans `StatsEnnemi.Moduler(Difficulte)`. La progression des vagues (Facile → Normal → Difficile) est encapsulée dans `CreateVague(int)`.

### Records pour les Value Objects

`CombatResult`, `StatsEnnemi`, `EnnemiBlueprint` et tous les `CombatEvent` sont des `record` C# : immutables, equality par valeur, syntaxe compacte avec `with` pour cloner. Distinction nette avec les `class` (`Personnage`, `Hero`, `Ennemi`, `CombatSession`) qui ont une identité et un état mutable.

### Composition au lieu d'héritage pour les héros

Une seule classe `Hero` reçoit sa compétence par injection (`ICombatAction competence` au constructeur). Plutôt que 3 classes `Guerrier`, `Mage`, `Voleur` qui n'ajouteraient aucun comportement, j'expose la variation via composition. Si demain une classe avait un vrai comportement unique (ex : un héros qui se régénère à 25% PV), je créerais une sous-classe — pas avant.
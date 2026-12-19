# RobotWar — Contexte projet pour Claude Code

> Les règles communes (comment travailler avec Hadrien, garde-fous, agents, leçons Unity/C#) sont dans `~/.claude/CLAUDE.md`. L'état du projet est dans Notion, page « État du projet » sous RobotWar ; les décisions sont dans le « Registre des décisions » (Projet = RobotWar). Ce fichier ne garde que ce qui est propre à RobotWar et stable.

Projet Notion : RobotWar

## Vue d'ensemble

Prototype de RTS solo sous **Unity 6.4**, développé pour démontrer des compétences plutôt que sortir un produit.

- Systèmes cœur : catégories d'unités ; double ressource **Réquisition** + **Modules IA** (capacité du réseau) ; bâtiments de production ; bonus/malus probabilistes liés à la charge réseau ; cinq types de dégâts ; points de capture ; entropie et surcadençage du réseau.
- Scripts dans `Assets/Script/`, un dossier par système (Building, IA, Network, Requisition, Unit, Game…). Plugin Odin Inspector.
- Vocabulaire : « renfort » plutôt que « vague ».

## Conventions du projet

- **ScriptableObjects** pour toutes les définitions de données, avec des fenêtres Editor custom pour créer les assets.
- Bâtiments : initialisation dans **`ABuildClass.Start()`** (`protected`). Un enfant qui déclare son propre `Start()` **doit appeler `base.Start()`**, sinon réquisition, durabilité et armure ne sont pas initialisées.
- **Une donnée = un seul propriétaire.** `IAManager` décide et possède ses données, les contrôleurs exécutent.
- Données par camp : classe C# `[Serializable]` (`NetworkData`, `RequisitionData`) tenue par un singleton unique et lue par `GetXxxData(faction)`, pas deux managers Joueur / IA dupliqués.
- `ReceiveOrder()` recrée un état à chaque appel : **jamais d'ordre à chaque frame**.
- Stats vs State : `UnitData` (SO) / `AUnitClass` (runtime). `AUnitClass.UnitKilled()` retire l'unité de `UnitManager` (`UnitDestroyed`) puis fait `Destroy(gameObject)` ; tout autre `Destroy` d'une unité doit passer par lui. `OnDestroy()` ne garde que le nettoyage (désabonnements).
- Destruction d'un bâtiment : chaque bâtiment décide dans son **`BuildDestroyed()`** (qui finit par `Destroy(gameObject)`) ; `ABuildClass.ForceDestroy()` l'appelle pour le debug. Jamais de logique de jeu (défaite, victoire) dans `OnDestroy()`.
- Singletons (`Singleton<T>`) : `Start`, `Update`, `OnEnable`, `OnDisable`, `OnDestroy` sont `virtual` → l'enfant écrit `protected override` et appelle `base.X()`.
- Unités : `AUnitClass` choisit et transmet (ordres, états, cible) ; ses composants font le travail. `HealthComponnent` (vie, armure, barre de vie), `TurretComponent` (visée, tir, recharge : la tourelle tire, l'unité choisit la cible), `EffectComponent` (effets réseau et leur icône), `ScanningComponent`. `AUnitClass.Awake` les initialise ; une donnée posée par le créateur (faction) est lue au moment de l'usage.
- Scènes : le build lance `PersistentScene` (managers seuls), qui charge `GameScene` en additif. Scènes de test : `TestScene`, `UnitTestScene`. Outils éditeur `Tools/IA Debug` et `Tools/Player Debug Tool`.

## Autres sources

- Notion : plans de test dans le Design Log (`Log Prog`) ; archive de l'ancien CLAUDE.md : « Archive : fichiers de suivi de session avant simplification ».
- Claude Docs : « Unifier les managers Joueur / IA », « Analyse des effets de surcharge réseau », « Contexte projet : CLAUDE.md court + doc d'état ».
- Le **board Miro** du Projet Claude d'origine n'est pas lisible depuis ici : demander son export si besoin.

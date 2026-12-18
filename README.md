# TP3GL — Simulation du stationnement

Pour développer, ouvrir TP3GL.sln avec le SDK .NET 10 et choisir InterfaceUtilisateur comme projet de démarrage sous Windows. Voir le [guide Windows](GUIDE-WINDOWS.md).

    dotnet run --project InterfaceUtilisateur

Pour créer le dossier autonome Windows x64 depuis les sources :

    dotnet publish InterfaceUtilisateur -c Release -r win-x64 --self-contained true -o ../Application

Le projet SharedKernel fourni dans SharedKernel_Code_Depart.zip cible .NET 8.
Restaurer les dépendances avec `dotnet restore` avant la première compilation.
Core utilise BaseEntity, IAggregateRoot et les spécifications de recherche.
Infrastructure traduit les critères en requêtes EF Core via IRepository<T>.
Les services restent synchrones. Les regroupements par mode de paiement
sont calculés dans EtatStatistique, sans option GroupBy du dépôt.

## Installer la base de simulation

Dans SQL Server Management Studio, se connecter à SQL Server 2022 avec un
compte autorisé à créer une base et ses tables. Ouvrir et exécuter entièrement
chaque fichier dans cet ordre, sur la même instance.

1. [01_Creation.sql](SQL/01_Creation.sql) crée TP3GL, les six tables, leurs clés et leurs index.
2. [02_Initialisation.sql](SQL/02_Initialisation.sql) ajoute les données de démonstration.

Sur une installation neuve, les deux barrières sont fermées et les 100 places
sont libres. Le tarif de semaine est de 5 $/h avec un plafond de 20 $ par 24 h.
En fin de semaine, les valeurs sont de 3 $/h et 15 $.
Les cartes ABO001 et ABO002 expirent le 31 décembre 2099. ABO003 est expirée.
Utiliser ABO999 pour simuler une carte inconnue.

On peut rejouer les deux scripts sans réinitialiser les tarifs, les barrières
ou les séjours. Ils ne migrent pas les anciennes colonnes d’un schéma différent.
Pour une installation neuve, utiliser une base dédiée vide ou inexistante.

## Vérifier les règles sans SQL Server
    dotnet test Tests --filter "Categorie!=SQL"

## Vérifier la persistance
Définir TP3_SQL_TEST dans l’environnement avec une chaîne de connexion SQL
Server vers une base dédiée nommée TP3GL_Tests. Utiliser un compte autorisé
à créer la base ou fournir une base vide. Ne jamais versionner le mot de passe.

    dotnet test Tests

Le test crée le schéma si nécessaire et conserve les tickets de test.
Il ouvre trois contextes EF successifs pour simuler une reprise aux barrières.
Les tests exécutent les deux scripts sur la base de test, y compris pendant un séjour.

## Conventions
Le jour de début de chaque période de 24 h fixe le prix et le plafond.
La carte reste valable le jour de son expiration. Le tarif du ticket est figé
à l’entrée. Le paiement autorise la sortie, seul le passage libère la place.

## Connexion du gestionnaire

Le script d’initialisation conserve le compte existant et son mot de passe.

Compte fictif de démonstration uniquement : `gestion@tp3.test` / `Parking-TP3!`.
SQL Server conserve un sel et une empreinte PBKDF2-SHA256 (600 000 itérations).
Le courriel est normalisé, le mot de passe respecte la casse et les espaces.

Utiliser une instance de ServiceGestion par session avec le même contexte EF
pour les deux dépôts et le stationnement chargé. SeConnecter renvoie un booléen.
En cas de refus, afficher « Courriel ou mot de passe incorrect ».
SeDeconnecter ou un échec de connexion retire le droit de modifier les tarifs.

## Tarifs et statistiques

Après connexion, ConsulterTarif et ModifierTarif donnent accès aux prix horaires
et plafonds de semaine et de fin de semaine. Les montants sont en dollars,
avec deux décimales au maximum. Un changement vaut pour les nouveaux tickets.

ConsulterEtat retourne les véhicules présents et les places libres du stationnement
partagé avec les bornes. ConsulterStatistiques reçoit une date et une période
(jour civil, semaine du lundi au dimanche ou mois civil). Le début est inclus,
la fin est exclue. Les horaires sont ceux de la simulation.

La fréquentation compte les passages d’entrée avec ticket ou abonnement.
Les recettes et la répartition par mode (nombre et montant) utilisent la date
du paiement accepté. Un séjour commencé dimanche et payé lundi compte donc
dans la fréquentation du dimanche et dans les recettes du lundi.

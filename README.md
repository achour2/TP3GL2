# TP3GL — première étape

Ouvrir TP3GL.sln avec le SDK .NET 10. Les écrans seront ajoutés plus tard.
Le dossier SharedKernel contient deux définitions provisoires à remplacer par
le code de départ du cours. Les dépôts et spécifications seront alors adaptés.

## Vérifier les règles sans SQL Server
    dotnet test Tests --filter "Categorie!=SQL"

## Vérifier la persistance
Définir TP3_SQL_TEST dans l’environnement avec une chaîne de connexion SQL
Server vers une base dédiée nommée TP3GL_Tests. Utiliser un compte autorisé
à créer la base ou fournir une base vide. Ne jamais versionner le mot de passe.

    dotnet test Tests

Le test crée le schéma si nécessaire et conserve les tickets de test.
Il ouvre trois contextes EF successifs pour simuler une reprise aux barrières.
La base de production et les scripts définitifs restent à préparer.

## Conventions
Le jour de début de chaque période de 24 h fixe le prix et le plafond.
La carte reste valable le jour de son expiration. Le tarif du ticket est figé
à l’entrée. Le paiement autorise la sortie, seul le passage libère la place.

## Connexion du gestionnaire

Après création du schéma EF Core, exécuter SQL/Gestionnaires.sql dans la base
de simulation. Le test SQL de connexion le fait automatiquement dans TP3GL_Tests.
Le script conserve un compte existant et ne change pas son mot de passe.

Compte fictif de démonstration uniquement : `gestion@tp3.test` / `Parking-TP3!`.
SQL Server conserve un sel et une empreinte PBKDF2-SHA256 (600 000 itérations).
Le courriel est normalisé, le mot de passe respecte la casse et les espaces.

Utiliser une instance de ServiceGestion par session avec le même contexte EF
pour les deux dépôts et le stationnement chargé. SeConnecter renvoie un booléen.
En cas de refus, afficher « Courriel ou mot de passe incorrect ».
SeDeconnecter ou un échec de connexion retire le droit de modifier les tarifs.
L’écran Windows Forms sera branché dans une étape ultérieure.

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

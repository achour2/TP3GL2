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

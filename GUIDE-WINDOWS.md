# Stationnement TP3 • Windows x64

## Démarrage

1. Extraire toute l’archive. Le dossier Application contient le programme et les bibliothèques .NET 10. SQL Server doit être installé séparément.
2. Dans SQL Server Management Studio, ouvrir la même instance que celle de l’application. Exécuter SQL/01_Creation.sql puis SQL/02_Initialisation.sql. Il faut les droits de création de base et de tables.
3. Avec SQL Server Express local (instance .\SQLEXPRESS) et une connexion Windows autorisée à lire et à modifier la base TP3GL, ouvrir Application/StationnementTP3.exe. Garder les DLL à côté de l’exécutable.

Pour une instance locale par défaut, ouvrir PowerShell dans le dossier extrait et lancer les deux commandes suivantes. Adapter Server au nom exact utilisé dans SSMS. Cette configuration de développement ne s’applique qu’à cette session PowerShell.

    $env:TP3_SQL = 'Server=localhost;Database=TP3GL;Integrated Security=True;TrustServerCertificate=True'
    .\Application\StationnementTP3.exe

## Parcours de démonstration

L’horloge du bandeau est manuelle. Elle démarre à l’heure locale. Les flèches du champ permettent de changer la date ou l’heure. Garder une chronologie croissante, notamment après un redémarrage.

1. Choisir un lundi à 9 h. À gauche, présenter un véhicule et prendre un ticket. La barrière se lève. Le bouton du capteur confirme le passage et referme la barrière.
2. Avancer de 40 minutes. À droite, présenter un véhicule. Le ticket est déjà sélectionné. Lire le ticket, choisir le débit puis simuler un refus. Réessayer par crédit avec un accord. Vérifier le numéro, les 5 $ et l’heure sur le reçu. Revenir à la barrière et confirmer la sortie.
3. Pour un abonné, présenter un véhicule et lire ABO001 à gauche. Confirmer le passage. Répéter à droite avec la même carte. Aucun paiement. Essayer ensuite ABO003 (expirée) et ABO999 (inconnue). Retirer le véhicule après un refus.
4. Ouvrir Espace gestion avec le compte fictif gestion@tp3.test et le mot de passe Parking-TP3! puis sélectionner la date de la démonstration. Sur une base neuve avec les tarifs initiaux, le jour affiche deux véhicules entrés, un crédit de 5 $, aucun débit et 100 places libres. Tester aussi Semaine et Mois.
5. Modifier un tarif et enregistrer. Seuls les nouveaux tickets prennent les nouveaux prix. Le bouton + 24 h permet de tester plusieurs tranches. Fermer la fenêtre de gestion termine la session.

Les numéros des tickets impayés sont relus depuis la base. La liste accepte aussi un numéro saisi pour tester un refus. Les positions des voitures après passage et le journal sont propres à la fenêtre courante.

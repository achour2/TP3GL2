using Microsoft.Data.SqlClient;
using Core;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public class TestsDepots
{
    /// <summary>Vérifie le contrat du cours et la recherche du séjour d’un abonné après relecture.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void DepotDuCoursEtCarteAbonne()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion));
        InstallerBase(connexion);
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        using var db = new StationnementDbContext(options);
        using var transaction = db.Database.BeginTransaction();
        SharedKernel.Interfaces.IRepository<Abonnement> cartes = new EfRepository<Abonnement>(db);
        var carte = cartes.Add(new Abonnement(Guid.NewGuid().ToString(), new DateOnly(2099, 1, 1)));
        db.ChangeTracker.Clear();
        Assert.Equal(carte.Numero, cartes.GetById(carte.Id).Numero);
        Assert.Equal(1, cartes.Count(Recherches.ParCarte(carte.Numero)));

        var depot = new DepotSejours(db);
        var entree = new ServiceEntree(depot.ChargerStationnement(), depot);
        var date = new DateTime(2026, 12, 18);
        entree.PresenterCarte(carte.Numero, date);
        entree.ConfirmerPassage(date);
        db.ChangeTracker.Clear();
        var sortie = new ServiceSortie(depot.ChargerStationnement(), depot, new SimulateurPaiement());
        sortie.PresenterCarte(carte.Numero, date.AddHours(1));
        Assert.True(sortie.ConfirmerPassage(date.AddHours(1)));
        Assert.Null(depot.SejourOuvert(carte.Numero));
    }

    /// <summary>Installe les scripts livrés dans une base réservée aux tests, jamais dans TP3GL.</summary>
    private static void InstallerBase(string connexion)
    {
        var options = new SqlConnectionStringBuilder(connexion);
        string nom = options.InitialCatalog;
        Assert.Matches(@"^TP3GL_Tests[A-Za-z0-9_]*$", nom);
        options.InitialCatalog = "master";
        using var serveur = new SqlConnection(options.ConnectionString);
        serveur.Open();

        foreach (string fichier in new[] { "01_Creation.sql", "02_Initialisation.sql" })
        {
            string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, fichier));
            script = script.Replace("[TP3GL]", "[" + nom + "]").Replace("N'TP3GL'", "N'" + nom + "'");
            // SQL Server Management Studio sépare les lots avec GO.
            foreach (string lot in script.ReplaceLineEndings("\n").Split("\nGO\n"))
            {
                using var commande = new SqlCommand(lot, serveur);
                commande.ExecuteNonQuery();
            }
        }
    }


    /// <summary>Vérifie après relecture SQL que chaque ticket garde son tarif et que les deux paiements figurent au bilan.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void TarifsEtStatistiquesApresRelecture()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion));
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        using var db = new StationnementDbContext(options);
        Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
        InstallerBase(connexion);

        // Annuler les changements du test à la fin de la transaction SQL.
        using var transaction = db.Database.BeginTransaction();
        var depot = new DepotSejours(db);
        var comptes = new DepotGestionnaires(db);
        var parking = depot.ChargerStationnement();
        var gestion = new ServiceGestion(comptes, parking, depot);
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
        gestion.ModifierTarif(new Tarif());
        var jour = new DateTime(2040, 1, 2, 9, 0, 0);
        var avant = gestion.ConsulterStatistiques(Periode.Jour, jour);
        var entree = new ServiceEntree(parking, depot);
        var numero = entree.DemanderTicket(jour).Numero;
        entree.ConfirmerPassage(jour);
        gestion.ModifierTarif(new Tarif(7.50m, 30, 4, 18));

        db.ChangeTracker.Clear();
        parking = depot.ChargerStationnement();
        gestion = new ServiceGestion(comptes, parking, depot);
        Assert.True(gestion.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
        var tarif = gestion.ConsulterTarif();
        Assert.Equal((7.50m, 30m, 4m, 18m),
            (tarif.HeureSemaine, tarif.PlafondSemaine, tarif.HeureFinSemaine, tarif.PlafondFinSemaine));

        var terminal = new SimulateurPaiement { Accepter = true };
        var sortie = new ServiceSortie(parking, depot, terminal);
        var fin = jour.AddMinutes(30);
        Assert.Equal(5, sortie.Payer(numero, fin, TypePaiement.Debit)!.Montant);
        sortie.ConfirmerPassage(fin);
        entree = new ServiceEntree(parking, depot);
        var nouveau = entree.DemanderTicket(fin);
        entree.ConfirmerPassage(fin);
        sortie.Payer(nouveau.Numero, fin.AddMinutes(20), TypePaiement.Credit);

        var bilan = gestion.ConsulterStatistiques(Periode.Jour, jour);
        Assert.Equal(avant.Vehicules + 2, bilan.Vehicules);
        Assert.Equal(avant.TotalDebit + 5, bilan.TotalDebit);
        Assert.Equal(avant.TotalCredit + 7.50m, bilan.TotalCredit);
        Assert.Equal(avant.ChiffreAffaires + 12.50m, bilan.ChiffreAffaires);
    }

    /// <summary>Vérifie que le script peut être rejoué et que seul le bon mot de passe ouvre la session de démonstration.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void ConnexionAvecLeCompteDeDemonstration()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion));
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        using var db = new StationnementDbContext(options);
        Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
        InstallerBase(connexion);
        InstallerBase(connexion);
        Assert.Single(db.Stationnements);
        Assert.Equal(2, db.Barrieres.Count());
        Assert.Equal(3, db.Abonnements.Count(a => a.Numero == "ABO001" || a.Numero == "ABO002" || a.Numero == "ABO003"));
        Assert.Single(db.Gestionnaires, g => g.Courriel == "gestion@tp3.test");

        var service = new ServiceGestion(new DepotGestionnaires(db), new Stationnement(), new DepotSejours(db));
        Assert.False(service.SeConnecter("gestion@tp3.test", "incorrect"));
        Assert.True(service.SeConnecter("gestion@tp3.test", "Parking-TP3!"));
    }

    /// <summary>Vérifie que le ticket, son paiement et les autorisations de passage survivent aux changements de contexte EF Core.</summary>
    [Fact]
    [Trait("Categorie", "SQL")]
    public void TicketReluApresRedemarrage()
    {
        string? connexion = Environment.GetEnvironmentVariable("TP3_SQL_TEST");
        Assert.False(string.IsNullOrWhiteSpace(connexion), "Définir TP3_SQL_TEST avec une base de test vide.");
        var options = new DbContextOptionsBuilder<StationnementDbContext>()
            .UseSqlServer(connexion).Options;
        DateTime debut = new DateTime(2026, 12, 18, 10, 0, 0);
        Guid numero;
        using (var db = new StationnementDbContext(options))
        {
            Assert.StartsWith("TP3GL_Tests", db.Database.GetDbConnection().Database);
            InstallerBase(connexion);
            var depot = new DepotSejours(db);
            var entree = new ServiceEntree(depot.ChargerStationnement(), depot);
            numero = entree.DemanderTicket(debut).Numero;
        }

        InstallerBase(connexion);
        using (var db = new StationnementDbContext(options))
        {
            var depot = new DepotSejours(db);
            var parking = depot.ChargerStationnement();
            var entree = new ServiceEntree(parking, depot);
            Assert.True(entree.ConfirmerPassage(debut));
            var terminal = new SimulateurPaiement { Accepter = true };
            var sortie = new ServiceSortie(parking, depot, terminal);
            Assert.Contains(numero, sortie.TicketsDisponibles());
            var paiement = sortie.Payer(numero, debut.AddMinutes(40), TypePaiement.Credit);
            Assert.DoesNotContain(numero, sortie.TicketsDisponibles());
            Assert.Equal(5, paiement!.Montant);
        }

        using (var db = new StationnementDbContext(options))
        {
            var depot = new DepotSejours(db);
            var parking = depot.ChargerStationnement();
            var ticket = Assert.IsType<TransactionTicket>(parking.Sortie.Autorisation);
            Assert.Equal(numero, ticket.Numero);
            Assert.NotNull(ticket.Paiement);
            Assert.Throws<InvalidOperationException>(() => parking.ConfirmerSortie(debut.AddMinutes(10)));
            Assert.True(parking.ConfirmerSortie(debut.AddHours(1)));
            depot.Enregistrer();
            Assert.Equal(100, parking.PlacesLibres);
        }
    }
}

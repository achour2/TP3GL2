using Core;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace InterfaceUtilisateur;

internal static class Program
{
    /// <summary>Assemble les services de la simulation autour du même stationnement.</summary>
    /// <remarks>La variable TP3_SQL permet de choisir le serveur. Sans configuration, le programme utilise SQL Server Express local avec le compte Windows.</remarks>
    [STAThread]
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-CA");
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        string connexion = Environment.GetEnvironmentVariable("TP3_SQL")
            ?? @"Server=.\SQLEXPRESS;Database=TP3GL;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";
        try
        {
            var options = new DbContextOptionsBuilder<StationnementDbContext>().UseSqlServer(connexion).Options;
            using var db = new StationnementDbContext(options);
            var depot = new DepotSejours(db);
            var parc = depot.ChargerStationnement();
            var terminal = new SimulateurPaiement();
            var entree = new ServiceEntree(parc, depot);
            var sortie = new ServiceSortie(parc, depot, terminal);
            var gestion = new ServiceGestion(new DepotGestionnaires(db), parc, depot);
            Application.Run(new FormPrincipal(parc, entree, sortie, gestion, terminal));
        }
        catch (Exception erreur)
        {
            MessageBox.Show("Vérifiez SQL Server, la variable TP3_SQL et les deux scripts SQL. " +
                "Relancez ensuite la simulation.\n\n" + erreur.GetBaseException().Message,
                "Simulation interrompue", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

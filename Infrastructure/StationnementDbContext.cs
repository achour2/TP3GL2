using Core;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class StationnementDbContext : DbContext
{
    public DbSet<Stationnement> Stationnements => Set<Stationnement>();
    public DbSet<Barriere> Barrieres => Set<Barriere>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Abonnement> Abonnements => Set<Abonnement>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<Gestionnaire> Gestionnaires => Set<Gestionnaire>();

    /// <summary>Transmet à EF Core les paramètres de connexion à la base choisie.</summary>
    public StationnementDbContext(DbContextOptions<StationnementDbContext> options)
        : base(options) { }

    /// <summary>Fixe la précision des montants SQL à dix chiffres, dont deux après la virgule.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder conventions)
    {
        conventions.Properties<decimal>().HavePrecision(10, 2);
    }

    /// <summary>Décrit les relations, les clés uniques et les contrôles de modifications concurrentes dans SQL Server.</summary>
    protected override void OnModelCreating(ModelBuilder modele)
    {
        var compte = modele.Entity<Gestionnaire>();
        compte.Property(g => g.Courriel).HasMaxLength(254);
        compte.HasIndex(g => g.Courriel).IsUnique();
        compte.Property<byte[]>("Sel").HasMaxLength(16).IsRequired();
        compte.Property<byte[]>("Empreinte").HasMaxLength(32).IsRequired();

        var parking = modele.Entity<Stationnement>();
        parking.ComplexProperty(p => p.TarifActuel);
        parking.HasOne(p => p.Entree).WithMany().OnDelete(DeleteBehavior.Restrict);
        parking.HasOne(p => p.Sortie).WithMany().OnDelete(DeleteBehavior.Restrict);
        parking.Property(p => p.Presents).IsConcurrencyToken();

        modele.Entity<Barriere>().HasOne(b => b.Autorisation).WithMany()
            .HasForeignKey("TransactionId").OnDelete(DeleteBehavior.Restrict);
        modele.Entity<Barriere>().Property<int?>("TransactionId").IsConcurrencyToken();

        modele.Entity<Transaction>().HasAlternateKey(t => t.Numero);
        var ticket = modele.Entity<TransactionTicket>();
        ticket.ComplexProperty(t => t.TarifEntree);
        ticket.HasOne(t => t.Paiement).WithOne()
            .HasForeignKey<Paiement>(p => p.NumeroTicket)
            .HasPrincipalKey<TransactionTicket>(t => t.Numero);

        modele.Entity<TransactionAbonnement>().HasOne<Abonnement>().WithMany()
            .HasForeignKey(t => t.NumeroCarte).HasPrincipalKey(a => a.Numero);
    }
}

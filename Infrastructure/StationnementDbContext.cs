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

    public StationnementDbContext(DbContextOptions<StationnementDbContext> options)
        : base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder conventions)
    {
        conventions.Properties<decimal>().HavePrecision(10, 2);
    }

    protected override void OnModelCreating(ModelBuilder modele)
    {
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

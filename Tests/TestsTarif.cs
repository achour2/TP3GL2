using Core;

namespace Tests;

public class TestsTarif
{
    /// <summary>Vérifie le rejet des montants négatifs, trop précis ou trop grands pour SQL Server.</summary>
    [Fact]
    public void RefuserLesMontantsInvalides()
    {
        Assert.Throws<ArgumentException>(() => new Tarif(-1));
        Assert.Throws<ArgumentException>(() => new Tarif(5, 20.001m));
        Assert.Throws<ArgumentException>(() => new Tarif(5, 20, 100000000m));
    }

    /// <summary>Vérifie l’arrondi des heures, les plafonds et le passage au tarif du samedi après 24 heures.</summary>
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 5)]
    [InlineData(60, 5)]
    [InlineData(61, 10)]
    [InlineData(600, 20)]
    [InlineData(1440, 20)]
    [InlineData(1441, 23)]
    [InlineData(2880, 35)]
    public void SejourDuVendredi(int minutes, int prix)
    {
        DateTime entree = new DateTime(2026, 12, 18, 9, 0, 0);
        DateTime sortie = entree.AddMinutes(minutes);
        Assert.Equal(prix, CalculateurTarif.Calculer(entree, sortie, new Tarif()));
    }
}

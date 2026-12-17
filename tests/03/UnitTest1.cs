using BibliothequeMetier;

namespace Ex03.Tests;

public class LivreTests
{
    [Fact]
    public void LivreCommenceDisponible()
    {
        var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
        Assert.False(livre.EstEmprunte);
    }

    [Fact]
    public void EmprunterPuisRendreChangeLEtat()
    {
        var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
        Assert.True(livre.Emprunter());
        Assert.True(livre.EstEmprunte);
        Assert.True(livre.Rendre());
        Assert.False(livre.EstEmprunte);
    }

    [Fact]
    public void DoubleEmpruntEstRefuse()
    {
        var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
        Assert.True(livre.Emprunter());
        Assert.False(livre.Emprunter());
        Assert.True(livre.EstEmprunte);
    }

    [Fact]
    public void RendreUnLivreDisponibleEstRefuse()
    {
        var livre = new Livre("Le Hobbit", "J. R. R. Tolkien");
        Assert.False(livre.Rendre());
    }
}

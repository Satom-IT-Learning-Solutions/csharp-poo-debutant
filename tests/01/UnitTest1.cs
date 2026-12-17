using BibliothequeMetier;

namespace Ex01.Tests;

public class LivreTests
{
    [Fact]
    public void ConstructeurConserveTitreEtAuteur()
    {
        var livre = new Livre("Dune", "Frank Herbert");
        Assert.Equal("Dune", livre.Titre);
        Assert.Equal("Frank Herbert", livre.Auteur);
    }

    [Fact]
    public void DeuxLivresSontDesInstancesDistinctes()
    {
        var premier = new Livre("Dune", "Frank Herbert");
        var second = new Livre("Dune", "Frank Herbert");
        Assert.NotSame(premier, second);
    }

    [Fact]
    public void LesLivresConserventLeursDonneesIndependantes()
    {
        var premier = new Livre("Dune", "Frank Herbert");
        var second = new Livre("Fondation", "Isaac Asimov");
        Assert.NotEqual(premier.Titre, second.Titre);
        Assert.NotEqual(premier.Auteur, second.Auteur);
    }
}

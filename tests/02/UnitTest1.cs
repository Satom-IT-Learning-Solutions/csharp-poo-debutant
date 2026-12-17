using System.Reflection;
using BibliothequeMetier;

namespace Ex02.Tests;

public class LivreTests
{
    [Fact]
    public void ConstructeurInitialiseUnLivre()
    {
        var livre = new Livre("Fondation", "Isaac Asimov");
        Assert.Equal("Fondation", livre.Titre);
        Assert.Equal("Isaac Asimov", livre.Auteur);
    }

    [Theory]
    [InlineData("", "Isaac Asimov")]
    [InlineData("  ", "Isaac Asimov")]
    [InlineData("Fondation", "")]
    [InlineData("Fondation", "  ")]
    public void ValeursInvalidesSontRefusees(string titre, string auteur)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Livre(titre, auteur));
    }

    [Theory]
    [InlineData(nameof(Livre.Titre))]
    [InlineData(nameof(Livre.Auteur))]
    public void ProprietesNePeuventPasEtreModifieesHorsConstruction(string nom)
    {
        var propriete = typeof(Livre).GetProperty(nom);
        Assert.NotNull(propriete);
        Assert.False(propriete.SetMethod?.IsPublic);
    }
}

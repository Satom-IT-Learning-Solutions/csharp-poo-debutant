using BibliothequeMetier;

namespace Ex05.Tests;

public class HeritageTests
{
    [Fact]
    public void DocumentEstAbstrait()
    {
        Assert.True(typeof(Document).IsAbstract);
    }

    [Fact]
    public void LivreHeriteDeDocument()
    {
        Assert.True(typeof(Document).IsAssignableFrom(typeof(Livre)));
        Assert.Equal("Dune", new Livre("Dune", "Frank Herbert").Titre);
    }

    [Fact]
    public void MagazineHeriteDeDocument()
    {
        Assert.True(typeof(Document).IsAssignableFrom(typeof(Magazine)));
        Assert.Equal(42, new Magazine("Science", 42).Numero);
    }

    [Fact]
    public void ChaqueTypeFournitSaDescription()
    {
        var livre = new Livre("Dune", "Frank Herbert");
        var magazine = new Magazine("Science", 42);
        Assert.DoesNotContain("[TODO]", livre.DescriptionCourte());
        Assert.DoesNotContain("[TODO]", magazine.DescriptionCourte());
        Assert.Contains(livre.Titre, livre.DescriptionCourte());
        Assert.Contains(magazine.Numero.ToString(), magazine.DescriptionCourte());
    }

    [Theory]
    [InlineData("", "Auteur")]
    [InlineData("Titre", "")]
    public void LivresInvalidesSontRefuses(string titre, string auteur)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Livre(titre, auteur));
    }

    [Fact]
    public void NumeroDeMagazineDoitEtrePositif()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Magazine("Science", 0));
    }
}

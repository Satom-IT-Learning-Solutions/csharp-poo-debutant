using BibliothequeMetier;

namespace Ex06.Tests;

public class PolymorphismeTests
{
    [Fact]
    public void CatalogueManipuleLesDocumentsParLeTypeCommun()
    {
        var catalogue = new Catalogue();
        Assert.True(catalogue.Ajouter(new Livre("Dune", "Frank Herbert")));
        Assert.True(catalogue.Ajouter(new Magazine("Science", 42)));
        Assert.Equal(2, catalogue.NombreDeDocuments);
        Assert.NotNull(catalogue.Rechercher("Dune"));
    }

    [Fact]
    public void LivreImplementeIEmpruntable()
    {
        Assert.True(typeof(IEmpruntable).IsAssignableFrom(typeof(Livre)));
    }

    [Fact]
    public void MagazineNEstPasEmpruntable()
    {
        Assert.False(typeof(IEmpruntable).IsAssignableFrom(typeof(Magazine)));
    }

    [Fact]
    public void CatalogueCompteParContratSansTesterLaClasseConcrete()
    {
        var catalogue = new Catalogue();
        var livre = new Livre("Dune", "Frank Herbert");
        catalogue.Ajouter(livre);
        catalogue.Ajouter(new Magazine("Science", 42));
        Assert.Equal(1, catalogue.NombreEmpruntables);
        Assert.True(livre.Emprunter());
        Assert.Equal(1, catalogue.NombreEmpruntables);
    }

    [Fact]
    public void DescriptionVarieSelonLeTypeConcret()
    {
        Document livre = new Livre("Dune", "Frank Herbert");
        Document magazine = new Magazine("Science", 42);
        Assert.Contains("Frank Herbert", livre.DescriptionCourte());
        Assert.Contains("42", magazine.DescriptionCourte());
    }
}

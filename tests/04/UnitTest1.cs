using BibliothequeMetier;

namespace Ex04.Tests;

public class CatalogueTests
{
    [Fact]
    public void CatalogueCompteLesLivresAjoutes()
    {
        var catalogue = new Catalogue();
        Assert.True(catalogue.Ajouter(new Livre("Dune", "Frank Herbert")));
        Assert.True(catalogue.Ajouter(new Livre("Fondation", "Isaac Asimov")));
        Assert.Equal(2, catalogue.NombreDeLivres);
    }

    [Fact]
    public void AjouterUnDoublonEstRefuse()
    {
        var catalogue = new Catalogue();
        Assert.True(catalogue.Ajouter(new Livre("Dune", "Frank Herbert")));
        Assert.False(catalogue.Ajouter(new Livre("Dune", "Frank Herbert")));
        Assert.Equal(1, catalogue.NombreDeLivres);
    }

    [Fact]
    public void RechercheRetourneUnLivreOuNul()
    {
        var catalogue = new Catalogue();
        var livre = new Livre("Dune", "Frank Herbert");
        catalogue.Ajouter(livre);
        Assert.Same(livre, catalogue.Rechercher("Dune"));
        Assert.Null(catalogue.Rechercher("Absent"));
    }

    [Fact]
    public void NullNePeutPasEtreAjoute()
    {
        var catalogue = new Catalogue();
        Assert.False(catalogue.Ajouter(null!));
    }
}

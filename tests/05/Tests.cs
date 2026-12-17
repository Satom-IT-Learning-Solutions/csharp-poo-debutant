namespace Ex05.Tests;

public class Exercice5Tests
{
    [Fact]
    public void DocumentEstAbstrait()
    {
        var document = Verif.Classe("Document");
        Verif.Attendre(document.IsAbstract, "Document abstrait", "instanciable", "Ajoutez le mot-clé abstract.");
    }

    [Theory]
    [InlineData("Livre")]
    [InlineData("Magazine")]
    [InlineData("Dvd")]
    public void ChaqueTypeEstUnDocument(string nom)
    {
        var classe = Verif.Classe(nom);
        Verif.Egal("Document", classe.BaseType?.Name, $"classe de base de {nom}", "Écrivez « : Document » et « : base(titre) ».");
    }

    [Theory]
    [InlineData("Livre", "Frank Herbert", "Frank Herbert")]
    [InlineData("Magazine", 42, "42")]
    [InlineData("Dvd", 155, "155")]
    public void ChaqueDescriptionEstSpecifique(string classe, object second, string attendu)
    {
        var texte = (string?)Verif.Appeler(Verif.Creer(classe, "Dune", second), "DescriptionCourte") ?? "";
        Verif.Attendre(texte.Contains("Dune") && texte.Contains(attendu), $"le titre et « {attendu} »", texte, "Redéfinissez DescriptionCourte avec override.");
    }

    [Theory]
    [InlineData("Magazine")]
    [InlineData("Dvd")]
    public void UneValeurNullePourUnNombreEstRefusee(string classe) =>
        Verif.Refuse(classe, "Lancez ArgumentOutOfRangeException si le nombre n'est pas positif.", "Titre", 0);

    [Fact]
    public void LeCatalogueAccepteTousLesDocuments()
    {
        var catalogue = Verif.Creer("Catalogue");
        var livre = Verif.Creer("Livre", "Dune", "Frank Herbert");
        Verif.Appeler(catalogue, "Ajouter", livre);
        Verif.Appeler(catalogue, "Ajouter", Verif.Creer("Magazine", "Science", 42));
        Verif.Egal(false, Verif.Appeler(catalogue, "Ajouter", Verif.Creer("Magazine", "SCIENCE", 42)), "Ajouter(doublon)", "Comparez DescriptionCourte sans la casse.");
        Verif.Egal(2, Verif.Lire(catalogue, "NombreDeDocuments"), "NombreDeDocuments", "TODO non complété : TODO 4.");
        Verif.Egal(1, Verif.Appeler(catalogue, "NombreDisponibles"), "NombreDisponibles()", "Un magazine n'est pas empruntable.");
    }
}

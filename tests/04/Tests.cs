namespace Ex04.Tests;

public class Exercice4Tests
{
    static object Livre(string titre, string auteur) => Verif.Creer("Livre", titre, auteur);
    static object Catalogue() => Verif.Creer("Catalogue");

    static object AvecDeuxLivres(out object dune)
    {
        var catalogue = Catalogue();
        dune = Livre("Dune", "Frank Herbert");
        Verif.Egal(true, Verif.Appeler(catalogue, "Ajouter", dune), "Ajouter(Dune)", "TODO non complété : TODO 2.");
        Verif.Appeler(catalogue, "Ajouter", Livre("Fondation", "Isaac Asimov"));
        return catalogue;
    }

    [Fact]
    public void LeCatalogueCompteLesLivres() =>
        Verif.Egal(2, Verif.Lire(AvecDeuxLivres(out _), "NombreDeLivres"), "NombreDeLivres", "TODO non complété : TODO 1.");

    [Fact]
    public void UnDoublonEstRefuse()
    {
        var catalogue = AvecDeuxLivres(out _);
        Verif.Egal(false, Verif.Appeler(catalogue, "Ajouter", Livre("DUNE", "frank herbert")), "Ajouter(doublon)", "Ignorez la casse.");
        Verif.Egal(true, Verif.Appeler(catalogue, "Ajouter", Livre("Dune", "Autre Auteur")), "Ajouter(même titre, autre auteur)", "Comparez titre ET auteur.");
        Verif.Egal(false, Verif.Appeler(catalogue, "Ajouter", new object?[] { null }), "Ajouter(null)", "Testez null en premier.");
    }

    [Fact]
    public void LaRechercheTrouveOuRetourneNull()
    {
        var catalogue = AvecDeuxLivres(out var dune);
        Verif.Attendre(ReferenceEquals(dune, Verif.Appeler(catalogue, "Rechercher", "dun")), "le livre Dune pour « dun »", "autre résultat", "TODO non complété : TODO 3.");
        Verif.Egal(null, Verif.Appeler(catalogue, "Rechercher", "Absent"), "Rechercher(Absent)", "Retournez null après la boucle.");
        Verif.Egal(null, Verif.Appeler(catalogue, "Rechercher", "  "), "Rechercher(vide)", "Un texte vide ne trouve rien.");
    }

    [Fact]
    public void LesLivresDisponiblesSontComptes()
    {
        var catalogue = AvecDeuxLivres(out var dune);
        Verif.Appeler(dune, "Emprunter");
        Verif.Egal(1, Verif.Appeler(catalogue, "NombreDisponibles"), "NombreDisponibles()", "Excluez les livres empruntés.");
    }
}

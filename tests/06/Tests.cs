namespace Ex06.Tests;

public class Exercice6Tests
{
    static object Catalogue()
    {
        var catalogue = Verif.Creer("Catalogue");
        Verif.Appeler(catalogue, "Ajouter", Verif.Creer("Livre", "Dune", "Frank Herbert"));
        Verif.Appeler(catalogue, "Ajouter", Verif.Creer("Magazine", "Science", 42));
        return catalogue;
    }

    [Theory]
    [InlineData("Emprunter")]
    [InlineData("Rendre")]
    public void LeContratDeclareLesOperations(string nom)
    {
        var contrat = Verif.Classe("IEmpruntable");
        Verif.Attendre(contrat.GetMethod(nom) is not null, $"IEmpruntable.{nom}", "absent", "TODO non complété : TODO 1.");
    }

    [Fact]
    public void SeulLeLivreRespecteLeContrat()
    {
        var contrat = Verif.Classe("IEmpruntable");
        Verif.Egal(true, contrat.IsAssignableFrom(Verif.Classe("Livre")), "Livre empruntable", "TODO non complété : TODO 2.");
        Verif.Egal(false, contrat.IsAssignableFrom(Verif.Classe("Magazine")), "Magazine empruntable", "Ne l'ajoutez pas à Magazine ni à Document.");
    }

    [Fact]
    public void LeCatalogueCompteLesEmpruntables() =>
        Verif.Egal(1, Verif.Lire(Catalogue(), "NombreEmpruntables"), "NombreEmpruntables", "TODO non complété : TODO 4.");

    [Fact]
    public void EmprunterToutNeCompteQueLesReussites()
    {
        var catalogue = Catalogue();
        Verif.Egal(1, Verif.Appeler(catalogue, "EmprunterTout"), "EmprunterTout()", "Comptez les appels à Emprunter qui retournent true.");
        Verif.Egal(0, Verif.Appeler(catalogue, "EmprunterTout"), "second EmprunterTout()", "Un document déjà emprunté ne compte pas.");
        Verif.Egal(0, Verif.Appeler(catalogue, "NombreDisponibles"), "NombreDisponibles()", "Utilisez le contrat IEmpruntable.");
    }
}

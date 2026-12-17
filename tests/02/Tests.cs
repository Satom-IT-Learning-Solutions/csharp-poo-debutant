namespace Ex02.Tests;

public class Exercice2Tests
{
    [Theory]
    [InlineData("Titre")]
    [InlineData("Auteur")]
    public void LesDonneesSontProtegees(string nom) => Verif.LectureSeule("Livre", nom);

    [Theory]
    [InlineData("", "Isaac Asimov")]
    [InlineData("   ", "Isaac Asimov")]
    public void UnTitreVideEstRefuse(string titre, string auteur) =>
        Verif.Refuse("Livre", "TODO non complété : TODO 3 dans le constructeur.", titre, auteur);

    [Theory]
    [InlineData("Fondation", "")]
    [InlineData("Fondation", "   ")]
    public void UnAuteurVideEstRefuse(string titre, string auteur) =>
        Verif.Refuse("Livre", "TODO non complété : TODO 4 dans le constructeur.", titre, auteur);

    [Fact]
    public void LeNombreDePagesDoitEtrePositif()
    {
        var livre = Verif.Creer("Livre", "Fondation", "Isaac Asimov");
        Verif.Egal(true, Verif.Appeler(livre, "DefinirNombreDePages", 255), "DefinirNombreDePages(255)", "Retournez true si la valeur est acceptée.");
        Verif.Egal(false, Verif.Appeler(livre, "DefinirNombreDePages", 0), "DefinirNombreDePages(0)", "Refusez zéro et les négatifs.");
        Verif.Egal(255, Verif.Lire(livre, "NombreDePages"), "NombreDePages", "Un refus ne doit rien modifier.");
        Verif.LectureSeule("Livre", "NombreDePages");
    }
}

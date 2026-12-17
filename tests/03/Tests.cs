namespace Ex03.Tests;

public class Exercice3Tests
{
    static object Livre() => Verif.Creer("Livre", "Le Hobbit", "J. R. R. Tolkien");

    [Fact]
    public void EmprunterChangeLEtat()
    {
        var livre = Livre();
        Verif.Egal(true, Verif.Appeler(livre, "Emprunter"), "Emprunter()", "TODO non complété : TODO 1.");
        Verif.Egal(true, Verif.Lire(livre, "EstEmprunte"), "EstEmprunte", "Modifiez l'état avant de retourner true.");
    }

    [Fact]
    public void UnDoubleEmpruntEstRefuse()
    {
        var livre = Livre();
        Verif.Egal(true, Verif.Appeler(livre, "Emprunter"), "premier emprunt", "TODO non complété : TODO 1.");
        Verif.Egal(false, Verif.Appeler(livre, "Emprunter"), "second emprunt", "Testez l'état avant de le modifier.");
    }

    [Fact]
    public void OnNeRendQuUneFois()
    {
        var livre = Livre();
        Verif.Appeler(livre, "Emprunter");
        Verif.Egal(true, Verif.Appeler(livre, "Rendre"), "Rendre()", "TODO non complété : TODO 2.");
        Verif.Egal(false, Verif.Lire(livre, "EstEmprunte"), "EstEmprunte", "Le retour doit changer l'état.");
        Verif.Egal(false, Verif.Appeler(livre, "Rendre"), "second Rendre()", "Refusez le retour d'un livre disponible.");
    }

    [Fact]
    public void SeulsLesEmpruntsReussisSontComptes()
    {
        var livre = Livre();
        Verif.Appeler(livre, "Emprunter");
        Verif.Appeler(livre, "Emprunter");
        Verif.Appeler(livre, "Rendre");
        Verif.Appeler(livre, "Emprunter");
        Verif.Egal(2, Verif.Lire(livre, "NombreEmprunts"), "NombreEmprunts", "Comptez seulement quand l'emprunt réussit.");
        Verif.LectureSeule("Livre", "NombreEmprunts");
    }
}

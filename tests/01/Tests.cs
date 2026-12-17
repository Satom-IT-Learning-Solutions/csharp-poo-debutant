namespace Ex01.Tests;

public class Exercice1Tests
{
    static object Livre(string titre, string auteur) => Verif.Creer("Livre", titre, auteur);

    [Fact]
    public void LeConstructeurConserveLAuteur() =>
        Verif.Egal("Frank Herbert", Verif.Lire(Livre("Dune", "Frank Herbert"), "Auteur"), "Auteur",
            "TODO non complété : regardez le TODO 1 dans Livre.cs.");

    [Fact]
    public void ChaqueLivreGardeSonAuteur()
    {
        var premier = Livre("Dune", "Frank Herbert");
        var second = Livre("Fondation", "Isaac Asimov");
        Verif.Egal("Frank Herbert", Verif.Lire(premier, "Auteur"), "Auteur du premier", "TODO non complété : TODO 1.");
        Verif.Egal("Isaac Asimov", Verif.Lire(second, "Auteur"), "Auteur du second", "Utilisez le paramètre, pas un texte fixe.");
    }

    [Fact]
    public void ChaqueLivreASonNumeroDeReference()
    {
        var premier = Livre("Dune", "Frank Herbert");
        var second = Livre("Dune", "Frank Herbert");
        Verif.Ecrire(premier, "NumeroReference", 1);
        Verif.Ecrire(second, "NumeroReference", 2);
        Verif.Egal(1, Verif.Lire(premier, "NumeroReference"), "NumeroReference du premier",
            "Chaque objet doit garder sa propre valeur.");
    }
}

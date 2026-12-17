using BibliothequeMetier;

public class MesTests
{
    // Exemple : préparer, agir, vérifier.
    [Fact]
    public void UnMagazineGardeSonNumero()
    {
        var magazine = new Magazine("Science", 42);
        Assert.Equal(42, magazine.Numero);
    }

    // TODO 4 : ajoutez un [Fact] qui vérifie qu'un numéro non numérique est refusé.
}

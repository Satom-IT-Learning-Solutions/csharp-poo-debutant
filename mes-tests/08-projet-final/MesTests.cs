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

    // Ajoutez vos tests : un cas normal et des cas limites par règle.
}

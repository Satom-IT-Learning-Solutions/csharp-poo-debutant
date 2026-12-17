namespace Ex07.Tests;

public class Exercice7Tests
{
    static object? Saisie(string nom, object?[] arguments)
    {
        var classe = Verif.Classe("Saisie");
        return Verif.Invoquer(classe, null, nom, arguments);
    }

    [Fact]
    public void UnNumeroPositifEstLu()
    {
        object?[] a = ["12", 0];
        Verif.Egal(true, Saisie("EssayerLireNumero", a), "EssayerLireNumero(\"12\")", "TODO non complété : TODO 1.");
        Verif.Egal(12, a[1], "numero", "Utilisez int.TryParse(texte, out numero).");
    }

    [Fact]
    public void LesSaisiesInvalidesSontRefusees()
    {
        object?[] bon = ["1", 0];
        Verif.Egal(true, Saisie("EssayerLireNumero", bon), "EssayerLireNumero(\"1\")", "TODO non complété : TODO 1.");
        foreach (var texte in new string?[] { "douze", "0", "-3", "", null })
            Verif.Egal(false, Saisie("EssayerLireNumero", [texte, 0]), $"EssayerLireNumero(\"{texte}\")", "Vérifiez la conversion ET le signe.");
    }

    [Fact]
    public void UnMagazineEstCreeSeulementSiLaSaisieEstValide()
    {
        var magazine = Saisie("CreerMagazine", ["Science", "42"]);
        Verif.Attendre(magazine is not null, "un Magazine", "null", "TODO non complété : TODO 2.");
        Verif.Egal(null, Saisie("CreerMagazine", ["  ", "42"]), "CreerMagazine(titre vide)", "Vérifiez le titre avant new.");
        Verif.Egal(null, Saisie("CreerMagazine", ["Science", "abc"]), "CreerMagazine(numéro invalide)", "Réutilisez EssayerLireNumero.");
    }

    [Fact]
    public void UnChoixDeMenuResteDansLesBornes()
    {
        object?[] a = ["3", 3, 0];
        Verif.Egal(true, Saisie("EssayerLireChoix", a), "EssayerLireChoix(\"3\", 3)", "La borne maximale est acceptée.");
        Verif.Egal(3, a[2], "choix", "Affectez le paramètre out.");
        Verif.Egal(false, Saisie("EssayerLireChoix", ["4", 3, 0]), "EssayerLireChoix(\"4\", 3)", "Refusez au-delà du maximum.");
        Verif.Egal(false, Saisie("EssayerLireChoix", ["0", 3, 0]), "EssayerLireChoix(\"0\", 3)", "Le premier choix est 1.");
    }
}

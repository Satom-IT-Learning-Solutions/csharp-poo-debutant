namespace BibliothequeMetier;

public static class Saisie
{
    public static bool EssayerLireNumero(string? texte, out int numero)
    {
        return int.TryParse(texte, out numero) && numero > 0;
    }

    public static Magazine? CreerMagazine(string? titre, string? texteNumero)
    {
        if (string.IsNullOrWhiteSpace(titre)) return null;
        if (!EssayerLireNumero(texteNumero, out var numero)) return null;
        return new Magazine(titre, numero);
    }

    public static bool EssayerLireChoix(string? texte, int maximum, out int choix)
    {
        return EssayerLireNumero(texte, out choix) && choix <= maximum;
    }
}

namespace BibliothequeMetier;

public class Livre
{
    public Livre(string titre, string auteur)
    {
        if (string.IsNullOrWhiteSpace(titre))
            throw new ArgumentException("Le titre ne peut pas être vide.", nameof(titre));
        if (string.IsNullOrWhiteSpace(auteur))
            throw new ArgumentException("L'auteur ne peut pas être vide.", nameof(auteur));

        Titre = titre;
        Auteur = auteur;
    }

    public string Titre { get; private set; }
    public string Auteur { get; private set; }
    public bool EstEmprunte { get; private set; }

    public bool Emprunter()
    {
        if (EstEmprunte) return false;
        EstEmprunte = true;
        return true;
    }

    public bool Rendre()
    {
        if (!EstEmprunte) return false;
        EstEmprunte = false;
        return true;
    }

    public string DescriptionCourte() =>
        $"{Titre} — {Auteur}";
}

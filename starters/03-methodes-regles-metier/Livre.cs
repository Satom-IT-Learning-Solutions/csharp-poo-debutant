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

    // TODO 1: vérifier que le livre n'est pas déjà emprunté.
    public bool Emprunter()
    {
        return false;
    }

    // TODO 2: vérifier que le livre est emprunté avant de le rendre.
    public bool Rendre()
    {
        return false;
    }

    public string DescriptionCourte() =>
        $"{Titre} — {Auteur}";
}

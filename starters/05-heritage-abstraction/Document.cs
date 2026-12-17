namespace BibliothequeMetier;

public abstract class Document
{
    protected Document(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre))
            throw new ArgumentException("Le titre ne peut pas être vide.", nameof(titre));
        Titre = titre;
    }

    public string Titre { get; }
    public abstract string DescriptionCourte();
}

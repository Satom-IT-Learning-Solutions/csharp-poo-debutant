namespace BibliothequeMetier;

public abstract class Document
{
    protected Document(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre))
            throw new ArgumentException("Le titre est obligatoire.", nameof(titre));
        Titre = titre;
    }

    public string Titre { get; private set; }
    public abstract string DescriptionCourte();
}

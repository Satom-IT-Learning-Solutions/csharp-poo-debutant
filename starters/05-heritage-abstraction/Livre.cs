namespace BibliothequeMetier;

public class Livre : Document
{
    public Livre(string titre, string auteur) : base(titre)
    {
        if (string.IsNullOrWhiteSpace(auteur))
            throw new ArgumentException("L'auteur ne peut pas être vide.", nameof(auteur));
        Auteur = auteur;
    }

    public string Auteur { get; }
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

    // TODO 1: décrire ce livre dans un texte propre à ce type.
    public override string DescriptionCourte() => "[TODO]";
}

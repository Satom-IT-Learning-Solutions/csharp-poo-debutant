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

    // TODO 1: implémenter IEmpruntable pour ce livre.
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

    public override string DescriptionCourte() => $"{Titre} — {Auteur}";
}

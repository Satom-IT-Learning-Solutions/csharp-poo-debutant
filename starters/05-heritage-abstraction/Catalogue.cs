namespace BibliothequeMetier;

public class Catalogue
{
    private readonly List<Livre> livres = new();

    public int NombreDeLivres => livres.Count;

    public bool Ajouter(Livre livre)
    {
        if (livre is null) return false;
        if (livres.Any(l =>
            l.Titre.Equals(livre.Titre, StringComparison.OrdinalIgnoreCase) &&
            l.Auteur.Equals(livre.Auteur, StringComparison.OrdinalIgnoreCase)))
            return false;
        livres.Add(livre);
        return true;
    }

    public Livre? Rechercher(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre)) return null;
        return livres.FirstOrDefault(l =>
            l.Titre.Contains(titre, StringComparison.OrdinalIgnoreCase));
    }
}

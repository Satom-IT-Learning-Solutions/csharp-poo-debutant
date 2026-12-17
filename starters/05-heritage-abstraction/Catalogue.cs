namespace BibliothequeMetier;

public class Catalogue
{
    // TODO 4 : le catalogue doit accepter tout Document (liste, Ajouter, Rechercher,
    //          compteur NombreDeDocuments). Doublon : même DescriptionCourte().
    private readonly List<Livre> livres = new();

    public int NombreDeLivres => livres.Count;

    public bool Ajouter(Livre livre)
    {
        if (livre is null) return false;
        foreach (var existant in livres)
        {
            if (string.Equals(existant.Titre, livre.Titre, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existant.Auteur, livre.Auteur, StringComparison.OrdinalIgnoreCase))
                return false;
        }
        livres.Add(livre);
        return true;
    }

    public Livre? Rechercher(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre)) return null;
        foreach (var existant in livres)
        {
            if (existant.Titre.Contains(titre, StringComparison.OrdinalIgnoreCase))
                return existant;
        }
        return null;
    }

    // TODO 5 : un magazine ne s'emprunte pas. Comptez seulement les livres disponibles.
    public int NombreDisponibles()
    {
        var total = 0;
        foreach (var existant in livres)
        {
            if (!existant.EstEmprunte)
                total++;
        }
        return total;
    }
}

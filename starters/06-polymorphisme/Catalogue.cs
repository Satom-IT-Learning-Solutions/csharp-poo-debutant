namespace BibliothequeMetier;

public class Catalogue
{
    private readonly List<Document> documents = new();

    public int NombreDeDocuments => documents.Count;

    public bool Ajouter(Document document)
    {
        if (document is null) return false;
        if (documents.Any(d => d.Titre.Equals(document.Titre, StringComparison.OrdinalIgnoreCase)))
            return false;
        documents.Add(document);
        return true;
    }

    public Document? Rechercher(string titre) =>
        documents.FirstOrDefault(d =>
            d.Titre.Contains(titre, StringComparison.OrdinalIgnoreCase));

    // TODO 2: compter les documents empruntables sans tester leur classe concrète.
    public int NombreEmpruntables => 0;
}

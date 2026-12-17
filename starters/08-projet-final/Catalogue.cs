namespace BibliothequeMetier;

public class Catalogue
{
    private readonly List<Document> documents = new();

    public int NombreDeDocuments => documents.Count;

    public bool Ajouter(Document document)
    {
        if (document is null) return false;
        foreach (var existant in documents)
        {
            if (string.Equals(existant.DescriptionCourte(), document.DescriptionCourte(), StringComparison.OrdinalIgnoreCase))
                return false;
        }
        documents.Add(document);
        return true;
    }

    public Document? Rechercher(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre)) return null;
        foreach (var existant in documents)
        {
            if (existant.Titre.Contains(titre, StringComparison.OrdinalIgnoreCase))
                return existant;
        }
        return null;
    }

    public int NombreDisponibles()
    {
        var total = 0;
        foreach (var existant in documents)
        {
            if (existant is IEmpruntable empruntable && !empruntable.EstEmprunte)
                total++;
        }
        return total;
    }

    public int NombreEmpruntables
    {
        get
        {
            var total = 0;
            foreach (var existant in documents)
            {
                if (existant is IEmpruntable)
                    total++;
            }
            return total;
        }
    }

    public int EmprunterTout()
    {
        var total = 0;
        foreach (var existant in documents)
        {
            if (existant is IEmpruntable empruntable && empruntable.Emprunter())
                total++;
        }
        return total;
    }
}

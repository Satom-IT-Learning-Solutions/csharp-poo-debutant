namespace BibliothequeMetier;

// TODO 2 : faites de Livre un Document ; Titre et sa validation passent dans Document.
// Ajoutez la description propre au livre.
public class Livre
{
    public Livre(string titre, string auteur)
    {
        if (string.IsNullOrWhiteSpace(titre))
            throw new ArgumentException("Le titre est obligatoire.", nameof(titre));
        if (string.IsNullOrWhiteSpace(auteur))
            throw new ArgumentException("L'auteur est obligatoire.", nameof(auteur));

        Titre = titre;
        Auteur = auteur;
    }

    public string Titre { get; private set; }
    public string Auteur { get; private set; }
    public int NumeroReference { get; set; }
    public int NombreDePages { get; private set; }
    public bool EstEmprunte { get; private set; }
    public int NombreEmprunts { get; private set; }

    public bool DefinirNombreDePages(int nombre)
    {
        if (nombre <= 0) return false;
        NombreDePages = nombre;
        return true;
    }

    public bool Emprunter()
    {
        if (EstEmprunte) return false;
        EstEmprunte = true;
        NombreEmprunts++;
        return true;
    }

    public bool Rendre()
    {
        if (!EstEmprunte) return false;
        EstEmprunte = false;
        return true;
    }
}

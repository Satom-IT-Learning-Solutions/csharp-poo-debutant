namespace BibliothequeMetier;

// TODO 2 : déclarez que Livre respecte le contrat IEmpruntable.
public class Livre : Document
{
    public Livre(string titre, string auteur) : base(titre)
    {
        if (string.IsNullOrWhiteSpace(auteur))
            throw new ArgumentException("L'auteur est obligatoire.", nameof(auteur));

        Auteur = auteur;
    }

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

    public override string DescriptionCourte() => $"{Titre} — {Auteur}";
}

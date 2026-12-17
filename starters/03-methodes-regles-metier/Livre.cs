namespace BibliothequeMetier;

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

    // Création autonome : ajoutez votre compteur sous cette ligne.

    public bool DefinirNombreDePages(int nombre)
    {
        if (nombre <= 0) return false;
        NombreDePages = nombre;
        return true;
    }

    public bool Emprunter()
    {
        // TODO 1 : refusez l'emprunt (false) si le livre est déjà emprunté ;
        //          sinon, changez l'état et retournez true.
        return false;
    }

    public bool Rendre()
    {
        // TODO 2 : refusez le retour (false) si le livre n'est pas emprunté ;
        //          sinon, changez l'état et retournez true.
        return false;
    }
}

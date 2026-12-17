namespace BibliothequeMetier;

public class Livre
{
    public Livre(string titre, string auteur)
    {
        // TODO 3 : ici, avant les affectations, lancez une ArgumentException
        //          si titre est vide ou ne contient que des espaces.
        // TODO 4 : juste en dessous, faites de même pour auteur.
        Titre = titre;
        Auteur = auteur;
    }

    // TODO 1 : interdisez la modification de Titre depuis l'extérieur de la classe.
    public string Titre { get; set; } = "";
    // TODO 2 : faites de même pour Auteur.
    public string Auteur { get; set; } = "";
    public int NumeroReference { get; set; }

    // Création autonome : ajoutez NombreDePages et DefinirNombreDePages sous cette ligne.
}

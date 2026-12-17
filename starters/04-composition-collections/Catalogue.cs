namespace BibliothequeMetier;

public class Catalogue
{
    private readonly List<Livre> livres = new();

    // TODO 1 : retournez le nombre réel de livres.
    public int NombreDeLivres => 0;

    public bool Ajouter(Livre livre)
    {
        // TODO 2 : refusez null et les doublons (même titre ET même auteur,
        //          sans tenir compte de la casse) ; sinon ajoutez et retournez true.
        return false;
    }

    public Livre? Rechercher(string titre)
    {
        // TODO 3 : retournez le premier livre dont le titre contient le texte cherché
        //          (sans tenir compte de la casse), ou null.
        return null;
    }

    // Création autonome : ajoutez NombreDisponibles() sous cette ligne.
}

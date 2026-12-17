namespace BibliothequeMetier;

public class Catalogue
{
    private readonly List<Livre> livres = new();

    // TODO 1: retourner le nombre réel de livres du catalogue.
    public int NombreDeLivres => 0;

    // TODO 2: ajouter le livre et signaler le résultat.
    public bool Ajouter(Livre livre)
    {
        return false;
    }

    // TODO 3: rechercher par titre sans exposer la liste modifiable.
    public Livre? Rechercher(string titre)
    {
        return null;
    }
}

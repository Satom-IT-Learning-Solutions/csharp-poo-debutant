namespace BibliothequeMetier;

public class Livre
{
    public Livre(string titre, string auteur)
    {
        Titre = titre;
        // TODO 1: conserver l'auteur fourni dans cette propriété.
        Auteur = "[TODO]";
    }

    public string Titre { get; set; } = "";
    public string Auteur { get; set; } = "";
}

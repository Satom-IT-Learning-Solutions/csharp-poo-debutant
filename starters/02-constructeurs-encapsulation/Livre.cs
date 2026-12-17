namespace BibliothequeMetier;

public class Livre
{
    public Livre(string titre, string auteur)
    {
        Titre = titre;
        Auteur = auteur;
    }

    // TODO 1: rendre l'affectation hors construction impossible.
    public string Titre { get; set; } = "";
    // TODO 2: rendre l'affectation hors construction impossible.
    public string Auteur { get; set; } = "";

    // TODO 3: refuser les titres et auteurs composés uniquement d'espaces.
}

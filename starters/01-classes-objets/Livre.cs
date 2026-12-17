namespace BibliothequeMetier;

// Exemple commenté.
// "class" décrit un modèle : chaque Livre créé aura ses propres données.
public class Livre
{
    // Le constructeur reçoit les valeurs données à "new Livre(...)".
    public Livre(string titre, string auteur)
    {
        Titre = titre;       // la propriété Titre reçoit le paramètre titre
        // TODO 1 : sur le modèle de la ligne ci-dessus, remplacez la ligne suivante
        //          pour que Auteur reçoive le paramètre auteur.
        Auteur = "[TODO]";
    }

    // Une propriété = un type, un nom, { get; set; } (lecture et écriture).
    public string Titre { get; set; } = "";
    public string Auteur { get; set; } = "";

    // Création autonome : ajoutez votre propriété sous cette ligne.
}

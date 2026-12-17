using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
var premier = new Livre("Dune", "Frank Herbert");
var second = new Livre("Dune", "Frank Herbert");
Console.WriteLine(premier.Titre);
Console.WriteLine(ReferenceEquals(premier, second));

// TODO 2 : sous cette ligne, affichez l'auteur de "premier" avec Console.WriteLine.

// TODO 3 : sous cette ligne, créez une variable "troisieme" contenant un autre livre,
//          puis affichez son titre et son auteur.

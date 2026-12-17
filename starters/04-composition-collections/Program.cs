using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
var a = new Livre("Dune", "Frank Herbert");
var b = new Livre("Dune", "Frank Herbert");
a.Emprunter();
Console.WriteLine(a.EstEmprunte);
Console.WriteLine(b.EstEmprunte);

// TODO 4 : créez un Catalogue, ajoutez-y "a" puis "b", et affichez NombreDeLivres.

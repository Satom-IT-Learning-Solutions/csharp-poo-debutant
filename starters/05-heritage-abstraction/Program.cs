using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
var catalogue = new Catalogue();
catalogue.Ajouter(new Livre("Dune", "Frank Herbert"));
var ajoute = catalogue.Ajouter(new Livre("DUNE", "FRANK HERBERT"));
Console.WriteLine(ajoute);
Console.WriteLine(catalogue.NombreDeLivres);

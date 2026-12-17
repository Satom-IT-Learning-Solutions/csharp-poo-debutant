using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
var original = new Livre("Fondation", "Isaac Asimov");
var copie = original;
copie.Titre = "Autre titre";
Console.WriteLine(original.Titre);

// TODO 5 : après les TODO 1 et 2, compilez, lisez l'erreur, puis retirez
//          la ligne de l'extrait ci-dessus qui n'est plus autorisée.

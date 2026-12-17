using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
try
{
    var invalide = new Livre("   ", "Anonyme");
    Console.WriteLine("Accepté");
}
catch (ArgumentException)
{
    Console.WriteLine("Refusé");
}

// TODO 3 : créez un livre valide, empruntez-le deux fois et affichez les deux résultats.

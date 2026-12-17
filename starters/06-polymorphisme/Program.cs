using BibliothequeMetier;

// Extrait à prédire (section 3 de la fiche)
List<Document> documents =
[
    new Livre("Dune", "Frank Herbert"),
    new Magazine("Science", 42)
];
foreach (var document in documents)
    Console.WriteLine(document.DescriptionCourte());

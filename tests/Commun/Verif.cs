using System.Reflection;
using BibliothequeMetier;

// Outils communs : les tests compilent même quand un membre n'existe pas encore,
// et chaque échec explique ce qui était attendu.
internal static class Verif
{
    private const BindingFlags Membres = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

    public static void Attendre(bool condition, string attendu, string observe, string piste) =>
        Assert.True(condition, $"\n[TEST] Attendu : {attendu}\n       Observé : {observe}\n       Piste   : {piste}");

    public static void Egal(object? attendu, object? observe, string quoi, string piste) =>
        Attendre(Equals(attendu, observe), $"{quoi} = {Montrer(attendu)}", Montrer(observe), piste);

    // Les textes sont entre guillemets, pour qu'un texte vide reste visible.
    private static string Montrer(object? valeur) =>
        valeur is string texte ? $"\"{texte}\"" : valeur?.ToString() ?? "null";

    public static Type Classe(string nom)
    {
        var type = typeof(Livre).Assembly.GetType($"BibliothequeMetier.{nom}");
        Attendre(type is not null, $"un type {nom}", "introuvable",
            $"TODO non complété : déclarez {nom} avec « public », dans l'espace de noms BibliothequeMetier.");
        return type!;
    }

    public static object Creer(string classe, params object?[] arguments)
    {
        try { return Activator.CreateInstance(Classe(classe), arguments)!; }
        catch (MissingMethodException)
        {
            Attendre(false, $"un constructeur de {classe} à {arguments.Length} paramètres", "introuvable",
                "Comparez l'ordre et le type des paramètres avec la fiche.");
            throw;
        }
    }

    public static void Refuse(string classe, string piste, params object?[] arguments)
    {
        var type = Classe(classe);
        var erreur = Record.Exception(() => Activator.CreateInstance(type, arguments));
        var cause = (erreur as TargetInvocationException)?.InnerException;
        Attendre(cause is ArgumentException,
            $"une ArgumentException pour {classe}({string.Join(", ", arguments.Select(a => $"\"{a}\""))})",
            cause?.GetType().Name ?? erreur?.GetType().Name ?? "aucune exception", piste);
    }

    private static PropertyInfo Propriete(Type type, string nom)
    {
        var propriete = type.GetProperty(nom, Membres);
        Attendre(propriete is not null, $"une propriété publique {type.Name}.{nom}", "introuvable",
            $"TODO non complété : ajoutez la propriété {nom}.");
        return propriete!;
    }

    public static object? Lire(object objet, string nom) => Propriete(objet.GetType(), nom).GetValue(objet);

    public static void Ecrire(object objet, string nom, object valeur)
    {
        var propriete = Propriete(objet.GetType(), nom);
        Attendre(propriete.SetMethod is { IsPublic: true }, $"{nom} modifiable", "lecture seule",
            "Utilisez { get; set; }.");
        propriete.SetValue(objet, valeur);
    }

    public static void LectureSeule(string classe, string nom)
    {
        var propriete = Propriete(Classe(classe), nom);
        Attendre(propriete.SetMethod is not { IsPublic: true }, $"{nom} non modifiable de l'extérieur",
            "modifiable", $"TODO non complété : regardez l'accesseur set de {nom}.");
    }

    // Les paramètres "out" sont relus dans le tableau "arguments".
    public static object? Invoquer(Type type, object? cible, string nom, object?[] arguments)
    {
        var methode = type.GetMethods(Membres)
            .FirstOrDefault(m => m.Name == nom && m.GetParameters().Length == arguments.Length);
        Attendre(methode is not null, $"une méthode publique {type.Name}.{nom} à {arguments.Length} paramètre(s)",
            "introuvable", $"TODO non complété : ajoutez la méthode {nom}.");
        return methode!.Invoke(cible, arguments);
    }

    public static object? Appeler(object objet, string nom, params object?[] arguments) =>
        Invoquer(objet.GetType(), objet, nom, arguments);
}

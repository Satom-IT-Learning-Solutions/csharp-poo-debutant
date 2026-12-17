namespace BibliothequeMetier;

public class Magazine : Document
{
    public Magazine(string titre, int numero) : base(titre)
    {
        if (numero <= 0)
            throw new ArgumentOutOfRangeException(nameof(numero), "Le numéro doit être positif.");
        Numero = numero;
    }

    public int Numero { get; private set; }
    public override string DescriptionCourte() => $"{Titre} — magazine n°{Numero}";
}

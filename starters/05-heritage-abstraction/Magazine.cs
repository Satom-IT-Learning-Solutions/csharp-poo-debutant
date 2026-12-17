namespace BibliothequeMetier;

public class Magazine : Document
{
    public Magazine(string titre, int numero) : base(titre)
    {
        if (numero <= 0)
            throw new ArgumentOutOfRangeException(nameof(numero), "Le numéro doit être positif.");
        Numero = numero;
    }

    public int Numero { get; }

    // TODO 2: décrire ce magazine avec son numéro.
    public override string DescriptionCourte() => "[TODO]";
}

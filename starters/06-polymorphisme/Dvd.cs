namespace BibliothequeMetier;

public class Dvd : Document
{
    public Dvd(string titre, int dureeMinutes) : base(titre)
    {
        if (dureeMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(dureeMinutes), "La durée doit être positive.");
        DureeMinutes = dureeMinutes;
    }

    public int DureeMinutes { get; private set; }
    public override string DescriptionCourte() => $"{Titre} — DVD de {DureeMinutes} min";
}

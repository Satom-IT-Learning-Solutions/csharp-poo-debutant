namespace BibliothequeMetier;

public interface IEmpruntable
{
    bool EstEmprunte { get; }
    bool Emprunter();
    bool Rendre();
}

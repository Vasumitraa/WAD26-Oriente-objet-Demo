namespace Classe03;

internal class Personne
{
    string Prenom { get; set; }
    int Age { get; set; }

    public void SePresenter()
    {
        Console.WriteLine($"Bonjour, je m'appelle {}");
    }
}

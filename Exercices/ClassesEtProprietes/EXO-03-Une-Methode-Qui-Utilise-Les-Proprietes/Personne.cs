namespace Classe03;

internal class Personne
{
    public string Prenom { get; set; }
    public int Age { get; set; }

    public void SePresenter()
    {
        Console.WriteLine($"Bonjour, je m'appelle {Prenom} et j'ai {Age} ans");
    }
}

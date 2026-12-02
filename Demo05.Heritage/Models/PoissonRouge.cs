namespace Demo05.Heritage.Models;

internal class PoissonRouge : Animal
{
    public double TempsSousLeau { get; set; }

    public bool PossedeNageoire { get; set; }

    // le mot : new
    // ici pas d'override => je redéfinis pas, je cache la méthode Crier() d'animal
    // c'est la dissimulation (voir étape 5 et 6)
    public new void Crier()
    {
        Console.WriteLine("Blub blub");
    }
}

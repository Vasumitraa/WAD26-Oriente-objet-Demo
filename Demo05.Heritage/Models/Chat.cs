namespace Demo05.Heritage.Models;


// classe enfant = Chat
// qui hérite de classe parent = Animal
// le ':' vous pouvez le traduire  "Est un"
// Chat est un animal
// le chat hérite de toute les caractèristique/propriété d'animal

// le mot : sealed
// personne ne peut hériter de Chat (voir étape 8)
internal sealed class Chat : FelixCastus //, FelixCastus l'héritage multiple est interdit en C#
{
    public double TaillePoile { get; set; }

    public double TailleQueu { get; set; }

    // le mot : override
    // je transforme le comportement de ma méthode Crier() dans animal
    // en un autre comportement
    // en gros je prend le dessus/j'écrase ma méthode Crier() dans animal
    public override void Crier()
    {
        // le mot : base
        // permet d'appeler une méthode ou une propriété du parents
        base.Crier();
        Console.WriteLine("Miaouuuu");
    }
}

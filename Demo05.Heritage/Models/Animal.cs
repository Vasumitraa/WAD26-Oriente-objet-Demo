namespace Demo05.Heritage.Models;


// ici on a crée notre classe parent
// la classe parent doit obligatoirement (C# ne vous dira aucune erreur mais c'est une erreur de conception)
// erreur de conception = une erreur logique
// avoir des propriété que tout les animaux possède
internal class Animal
{
    public double Taille { get; set; }

    public double Poids { get; set; }

    public string Espece { get; set; }

    public int Age { get; set; }

    // chaque animal possède un crie
    // le mot : virtual me permet de redéfinir la méthode dans mes classes enfant
    public virtual void Crier()
    {
        Console.WriteLine("Crie");
    }
}

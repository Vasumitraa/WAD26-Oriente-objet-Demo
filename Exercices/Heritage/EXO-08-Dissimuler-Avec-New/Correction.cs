// ===================================================================================
//  CORRECTION — EXO 08 — Dissimuler avec new (et son danger)
// ===================================================================================

namespace Heritage08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        // la variable est de type Pingouin => pas de surprise
        Pingouin pingouin = new Pingouin { Nom = "Pingu" };

        Console.WriteLine("Pingouin dans une variable Pingouin :");
        pingouin.Voler();
        pingouin.Crier();

        Console.WriteLine();

        // consigne 6
        // la variable est de type Oiseau
        // mais l'objet dedans c'est un Pingouin
        Oiseau oiseau = new Pingouin { Nom = "Pingu" };

        Console.WriteLine("Pingouin dans une variable Oiseau :");
        // new => on passe dans le Voler() d'Oiseau !! => "Pingu s'envole"
        oiseau.Voler();
        // override => on passe dans le Crier() du Pingouin => "Pingu fait couac"
        oiseau.Crier();

        // consigne 7
        // c'est Voler() qui repasse chez le parent
        // car avec new on a pas redéfini la méthode, on l'a juste cachée
        // la cachette marche seulement quand la variable est de type Pingouin
        // avec override, c'est toujours la méthode de l'objet (le pingouin) qui est appelée

        // consigne 8
        // toujours préférer override
        // new seulement si on a pas le choix
        // ex : la classe Oiseau a été écrite par quelqu'un d'autre
        // et on peut pas la modifier pour mettre virtual

        // ranger un enfant dans une variable du parent
        // ça s'appelle le polymorphisme => chapitre suivant
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Oiseau
    {
        public string Nom { get; set; }

        // pas de virtual
        public void Voler()
        {
            Console.WriteLine($"{Nom} s'envole");
        }

        // virtual => les enfants peuvent redéfinir
        public virtual void Crier()
        {
            Console.WriteLine($"{Nom} fait cui cui");
        }
    }

    internal class Pingouin : Oiseau
    {
        // consigne 2
        // sans new => avertissement CS0108
        // Pingouin.Voler() masque le membre hérité Oiseau.Voler()
        // ça compile quand même mais Visual Studio veut qu'on dise clairement qu'on cache la méthode

        // consigne 3
        // new => je cache (je dissimule) le Voler() d'Oiseau
        // le new on le met seulement dans l'enfant
        public new void Voler()
        {
            Console.WriteLine($"{Nom} ne vole pas, il nage");
        }

        // consigne 4
        // override => je redéfinis le Crier() d'Oiseau
        public override void Crier()
        {
            Console.WriteLine($"{Nom} fait couac");
        }
    }
}

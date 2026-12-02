// ===================================================================================
//  CORRECTION — EXO 05 — Redéfinir une méthode : virtual et override
// ===================================================================================

namespace Heritage05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Guitare guitare = new Guitare { Nom = "La guitare" };
        Batterie batterie = new Batterie { Nom = "La batterie" };
        Flute flute = new Flute { Nom = "La flûte" };

        // la méthode redéfinie dans Guitare
        guitare.Jouer();
        // la méthode redéfinie dans Batterie
        batterie.Jouer();
        // pas d'override dans Flute => la méthode d'Instrument
        flute.Jouer();

        // consigne 7
        // virtual c'est pas obligatoire, c'est un choix
        // est-ce que je veux que mes enfants puissent changer ce comportement ?
        // et override non plus c'est pas obligatoire
        // la flûte est contente avec la version du parent => elle redéfinit rien
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Instrument
    {
        public string Nom { get; set; }

        // consigne 3
        // virtual => j'autorise les enfants à redéfinir Jouer()
        public virtual void Jouer()
        {
            Console.WriteLine($"{Nom} fait un son");
        }
    }

    // consigne 2
    // sans virtual dans Instrument => erreur CS0506
    // on peut pas redéfinir une méthode que le parent n'a pas autorisée
    internal class Guitare : Instrument
    {
        // override => je redéfinis la méthode Jouer() d'Instrument
        public override void Jouer()
        {
            Console.WriteLine($"{Nom} fait gling gling");
        }
    }

    // consigne 4
    internal class Batterie : Instrument
    {
        public override void Jouer()
        {
            Console.WriteLine($"{Nom} fait boum boum");
        }
    }

    // consigne 5
    // rien dedans => elle garde le Jouer() d'Instrument
    internal class Flute : Instrument
    {
    }
}

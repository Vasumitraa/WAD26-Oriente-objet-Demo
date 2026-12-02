// ===================================================================================
//  CORRECTION — EXO 02 — Héritage en cascade (et un seul parent)
// ===================================================================================

namespace Heritage02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Chien chien = new Chien
        {
            // propriété du chien
            Race = "Berger allemand",

            // propriété du mammifère
            NombrePattes = 4,

            // propriété de l'animal (en passant par Mammifere)
            Nom = "Rex"
        };

        // vient d'Animal
        chien.Manger();
        // vient de Mammifere
        chien.Marcher();
        // vient de Chien
        chien.Aboyer();

        // consigne 5
        // Chien : Mammifere et Mammifere : Animal
        // donc le chien récupère tout ce qu'a le mammifère
        // et le mammifère a déjà tout ce qu'a l'animal
        // les propriétés ET les méthodes => tout descend
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Animal
    {
        public string Nom { get; set; }

        public void Manger()
        {
            Console.WriteLine($"{Nom} mange");
        }
    }

    // consigne 2
    internal class Mammifere : Animal
    {
        public int NombrePattes { get; set; }

        public void Marcher()
        {
            // Nom vient d'Animal => on peut l'utiliser ici
            Console.WriteLine($"{Nom} marche sur {NombrePattes} pattes");
        }
    }

    // consigne 3
    // héritage en cascade possible
    internal class Chien : Mammifere
    {
        public string Race { get; set; }

        public void Aboyer()
        {
            Console.WriteLine($"{Nom} le {Race} fait wouf !");
        }
    }

    // consigne 6
    // erreur CS1721 => la classe Chat ne peut pas avoir plusieurs classes de base
    // l'héritage multiple est interdit en C#
    // une classe a UN SEUL parent (mais ce parent peut avoir un parent, etc.)
    //internal class Chat : Mammifere, Animal
    //{
    //}
}

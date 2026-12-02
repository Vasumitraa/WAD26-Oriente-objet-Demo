// ===================================================================================
//  CORRECTION — EXO 03 — private set ou protected set ?
// ===================================================================================

namespace Heritage03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Magicien magicien = new Magicien { Nom = "Merlin" };

        // Combattre vient de Personnage
        magicien.Combattre();
        magicien.Afficher();

        // LireUnLivre vient de Magicien
        magicien.LireUnLivre();
        magicien.Afficher();

        // consigne 5
        // erreur CS0272 => l'accesseur set n'est pas accessible
        // protected => la classe et ses enfants
        // Program.cs c'est ni Personnage ni un enfant => pas le droit
        //magicien.Experience = 1000;
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Personnage
    {
        public string Nom { get; set; }

        // consigne 2
        // avec private set => erreur CS0272 dans Magicien
        // private => seulement dans Personnage, même pas dans ses enfants
        // l'enfant récupère Experience... mais il a pas le droit de la changer
        //public int Experience { get; private set; }

        // consigne 3
        // protected set => Personnage ET ses enfants peuvent changer Experience
        public int Experience { get; protected set; }

        public void Combattre()
        {
            Experience += 10;
        }

        public void Afficher()
        {
            Console.WriteLine($"{Nom} a {Experience} points d'expérience");
        }
    }

    // consigne 2
    internal class Magicien : Personnage
    {
        public void LireUnLivre()
        {
            // marche seulement avec protected set (ou public set)
            Experience += 50;
        }
    }
}

// ===================================================================================
//  CORRECTION — EXO 06 — Redéfinir ToString()
// ===================================================================================

namespace Heritage06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        Livre livre1 = new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry", NombrePages = 96 };

        // consigne 2 et 4
        // AVANT l'override => Heritage06.Livre (le ToString de object)
        // APRÈS l'override => Le Petit Prince de Saint-Exupéry (96 pages)
        // Console.WriteLine(livre1) appelle livre1.ToString() tout seul
        //Console.WriteLine(livre1);

        // consigne 5
        // ToString() est virtual dans object
        // et Livre hérite de object (même si on l'écrit pas)
        // donc on a le droit de la redéfinir

        // consigne 6
        Livre livre2 = new Livre { Titre = "L'Étranger", Auteur = "Camus", NombrePages = 184 };

        List<Livre> livres = new List<Livre>();
        livres.Add(livre1);
        livres.Add(livre2);

        foreach (Livre livre in livres)
        {
            // notre ToString() redéfini
            Console.WriteLine(livre);
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Livre

    // consigne 1
    internal class Livre
    {
        public string Titre { get; set; }

        public string Auteur { get; set; }

        public int NombrePages { get; set; }

        // consigne 3
        // override => je redéfinis le ToString() de object
        // string => elle renvoie du texte
        public override string ToString()
        {
            return $"{Titre} de {Auteur} ({NombrePages} pages)";
        }
    }
}

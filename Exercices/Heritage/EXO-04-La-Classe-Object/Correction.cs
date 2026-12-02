// ===================================================================================
//  CORRECTION — EXO 04 — object : la classe de base universelle
// ===================================================================================

namespace Heritage04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        Livre livre1 = new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry" };

        // ToString() on l'a jamais écrite => elle vient de object
        // par défaut elle affiche le nom complet de la classe (namespace + classe)
        // ici ça affiche Heritage04.Correction+Livre
        // car la classe est rangée DANS Correction
        // chez toi ça affiche bien Heritage04.Livre
        Console.WriteLine(livre1.ToString());

        // consigne 3
        // GetType() vient aussi de object => le type de l'objet
        Console.WriteLine($"Type : {livre1.GetType().Name}");

        // consigne 4
        Livre livre2 = new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry" };

        // False => 2 new => 2 objets différents dans la mémoire
        // par défaut Equals compare les références, pas les valeurs
        Console.WriteLine($"livre1 Equals livre2 : {livre1.Equals(livre2)}");

        // consigne 5
        // pas de new => livre3 pointe sur le MÊME objet que livre1
        Livre livre3 = livre1;

        // True => même référence
        Console.WriteLine($"livre1 Equals livre3 : {livre1.Equals(livre3)}");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Livre

    // consigne 1 et 6
    // : object => ça change rien
    // si on met rien, C# fait hériter de object tout seul
    // object c'est la mère de toutes les classes
    internal class Livre : object
    {
        public string Titre { get; set; }

        public string Auteur { get; set; }
    }
}

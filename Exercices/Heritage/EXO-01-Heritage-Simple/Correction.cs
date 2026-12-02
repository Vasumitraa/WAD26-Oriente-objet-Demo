// ===================================================================================
//  CORRECTION — EXO 01 — Héritage simple : le :
// ===================================================================================

namespace Heritage01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Voiture voiture = new Voiture
        {
            // la propriété de la voiture
            NombrePortes = 5,

            // les propriétés du véhicule
            // on les a pas écrites dans Voiture
            // pourtant elles sont là => c'est l'héritage
            Marque = "Peugeot",
            VitesseMax = 180
        };

        // consigne 4
        Console.WriteLine($"Marque : {voiture.Marque}");
        Console.WriteLine($"Vitesse max : {voiture.VitesseMax} km/h");
        Console.WriteLine($"Nombre de portes : {voiture.NombrePortes}");

        // consigne 5
        // Marque vient de Vehicule (le parent)
        // Voiture : Vehicule => la voiture récupère tout ce qu'a le véhicule

        // consigne 6
        // erreur CS0117 => Vehicule ne contient pas de définition pour NombrePortes
        // l'héritage ça marche que dans un sens : du parent vers l'enfant
        // un véhicule c'est pas forcément une voiture (une moto n'a pas de portes)
        //Vehicule vehicule = new Vehicule { NombrePortes = 3 };
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // Vehicule = la classe parent (ou classe de base)
    internal class Vehicule
    {
        public string Marque { get; set; }

        public int VitesseMax { get; set; }
    }

    // consigne 2
    // Voiture = la classe enfant (ou classe dérivée)
    // le ':' => "est un" => une voiture est un véhicule
    internal class Voiture : Vehicule
    {
        public int NombrePortes { get; set; }
    }
}

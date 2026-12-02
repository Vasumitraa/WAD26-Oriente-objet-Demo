// ===================================================================================
//  CORRECTION — EXO 09 — Interdire avec sealed
// ===================================================================================

namespace Heritage09;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 6
        Telephone telephone = new Telephone { Marque = "Nokia" };
        Smartphone smartphone = new Smartphone { Marque = "Samsung" };
        SmartphonePliable pliable = new SmartphonePliable { Marque = "Motorola" };

        telephone.Sonner();
        smartphone.Sonner();
        pliable.Sonner();

        // consigne 7
        // le pliable a plus le droit de redéfinir Sonner() (sealed dans Smartphone)
        // donc il garde celle de son parent : Smartphone
        // et oui on peut toujours créer des SmartphonePliable
        // sealed empêche d'HÉRITER, pas de créer des objets
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Telephone
    {
        public string Marque { get; set; }

        public virtual void Sonner()
        {
            Console.WriteLine($"{Marque} fait dring dring !");
        }
    }

    // consigne 2
    internal class Smartphone : Telephone
    {
        // consigne 4
        // sealed override => je redéfinis Sonner()
        // mais mes enfants n'ont plus le droit de la redéfinir
        // ils peuvent toujours hériter de Smartphone
        public sealed override void Sonner()
        {
            Console.WriteLine($"{Marque} joue ta musique préférée");
        }
    }

    // consigne 3 et 5
    // sealed => personne ne peut hériter de SmartphonePliable
    internal sealed class SmartphonePliable : Smartphone
    {
        // consigne 4
        // erreur CS0239 => impossible de substituer Smartphone.Sonner() car il est sealed
        //public override void Sonner()
        //{
        //    Console.WriteLine($"{Marque} s'ouvre et joue ta musique");
        //}
    }

    // consigne 5
    // erreur CS0509 => dérivation du type sealed SmartphonePliable impossible
    //internal class SmartphoneTriple : SmartphonePliable
    //{
    //}
}

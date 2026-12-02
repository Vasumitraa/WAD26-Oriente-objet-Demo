// ===================================================================================
//  CORRECTION — EXO 10 — Bank : Compte, Courant et Epargne
// ===================================================================================

namespace Heritage10;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        try
        {
            // consigne 6
            Courant courant = new Courant
            {
                // d'abord la propriété du Courant
                LigneCredit = -500,

                // ensuite la propriété qu'il hérite de Compte
                Numero = "BE01"
            };

            // Depot vient de Compte
            courant.Depot(100);
            // 100 - 300 = -200 => autorisé car la ligne de crédit est à -500
            courant.Retrait(300);

            Console.WriteLine($"{courant.Numero} : {courant.Solde} EUR");

            // consigne 7
            Epargne epargne = new Epargne { Numero = "BE02" };

            epargne.Depot(1000);
            epargne.Retrait(200);

            Console.WriteLine($"{epargne.Numero} : {epargne.Solde} EUR");
            Console.WriteLine($"Dernier retrait : {epargne.DateDernierRetrait}");

            // consigne 8
            // 800 - 5000 => négatif => throw dans Epargne
            // on part direct dans le catch
            epargne.Retrait(5000);

            Console.WriteLine("on arrive jamais ici");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERREUR : {ex.Message}");
        }

        // consigne 9
        // a. Depot() est dans Compte
        //    Courant et Epargne sont des Compte => ils l'héritent
        //    on l'écrit une fois, ça marche pour tous les enfants
        //
        // b. les enfants vérifient leur règle
        //    puis c'est base.Retrait() (dans Compte) qui change le Solde
        //    donc le Solde est changé seulement DANS Compte => private set suffit
        //    si Courant ou Epargne faisaient   Solde -= montant;   eux-mêmes
        //    là il faudrait un protected set (voir exo 03)
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    // tout ce qui est commun à Courant et Epargne
    internal class Compte
    {
        public string Numero { get; set; }

        // private set => seulement Compte peut changer le solde
        public decimal Solde { get; private set; }

        public void Depot(decimal montant)
        {
            if (montant < 0)
            {
                throw new Exception("Le montant que vous voulez déposer est négatif ce qui est interdit");
            }

            Solde += montant;
        }

        // virtual => les enfants peuvent redéfinir le retrait
        public virtual void Retrait(decimal montant)
        {
            if (montant < 0)
            {
                throw new Exception("Le montant que vous voulez retirer est négatif ce qui est interdit");
            }

            Solde -= montant;
        }
    }

    // consigne 2 et 4
    // sealed => personne ne peut hériter de Courant
    internal sealed class Courant : Compte
    {
        public decimal LigneCredit
        {
            get;
            set
            {
                if (value > 0)
                {
                    throw new Exception("une ligne de crédit est négatif ou égale à 0");
                }

                field = value;
            }
        }

        // override => le retrait d'un Courant a sa propre règle
        public override void Retrait(decimal montant)
        {
            // je vérifie MA règle : la ligne de crédit
            if (Solde - montant < LigneCredit)
            {
                throw new Exception($"Votre retrait de {montant} dépasse votre ligne de Credit qui est de {LigneCredit}");
            }

            // base => je laisse Compte faire le retrait
            base.Retrait(montant);
        }
    }

    // consigne 3 et 4
    internal sealed class Epargne : Compte
    {
        // private set => la date change seulement quand on fait un retrait
        public DateTime DateDernierRetrait { get; private set; }

        public override void Retrait(decimal montant)
        {
            // je vérifie MA règle : jamais en négatif
            if (Solde - montant < 0)
            {
                throw new Exception("Le solde d'un compte épargne ne peut pas être négatif");
            }

            DateDernierRetrait = DateTime.Now;

            base.Retrait(montant);
        }
    }
}

// ===================================================================================
//  CORRECTION — EXO 07 — Appeler la version du parent avec base
// ===================================================================================

namespace Heritage07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Employe employe = new Employe { Nom = "Tom" };

        Manager manager = new Manager
        {
            Equipe = "Marketing",
            Nom = "Sarah"
        };

        employe.Presenter();
        manager.Presenter();

        // consigne 3 (question)
        // sans base.Presenter() => Sarah dit plus bonjour !
        // l'override a remplacé tout le Presenter() d'Employe

        // consigne 5
        // base.Presenter() en dernier => l'ordre des lignes change
        // Je gère l'équipe Marketing
        // Bonjour, je m'appelle Sarah
        // base.Presenter() c'est un appel de méthode comme un autre
        // il s'exécute là où on l'écrit

        // consigne 6
        // si on recopie le Console.WriteLine
        // le jour où on change le message dans Employe
        // faut aussi aller le changer dans Manager (et on va l'oublier)
        // avec base => on change à un seul endroit
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Employe
    {
        public string Nom { get; set; }

        public virtual void Presenter()
        {
            Console.WriteLine($"Bonjour, je m'appelle {Nom}");
        }
    }

    // consigne 2
    internal class Manager : Employe
    {
        public string Equipe { get; set; }

        public override void Presenter()
        {
            // consigne 4
            // base => le parent
            // j'appelle le Presenter() d'Employe
            // je garde ce que fait le parent...
            base.Presenter();

            // ...et je rajoute mon truc en plus
            Console.WriteLine($"Je gère l'équipe {Equipe}");
        }
    }
}

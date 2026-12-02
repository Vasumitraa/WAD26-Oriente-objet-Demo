using Demo05.Heritage.Steps;

HeritageSimple.Executer();
Continuer();

HeritageEnCascade.Executer();
Continuer();

ClasseDeBaseUniverselle.Executer();
Continuer();

RedefinirUneMethode.Executer();
Continuer();

DissimulerUneMethode.Executer();
Continuer();

DangerDeLaDissimulation.Executer();
Continuer();

AppelerLaVersionDeBase.Executer();
Continuer();

InterdireLHeritage.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}

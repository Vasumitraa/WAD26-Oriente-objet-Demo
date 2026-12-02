// ===================================================================================
//  EXO 10 — Bank : Compte, Courant et Epargne
//  Exercices · L'héritage
// ===================================================================================
//
//  🎯 OBJECTIF
//     Tout mettre ensemble sur le projet Bank : ranger ce qui est COMMUN à Courant et Epargne
//     dans un parent   Compte,   et ne garder dans les enfants que ce qui change.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « L'héritage » (l'exercice Epargne / Compte)
//     Exo 03 (protected set), Exo 05 (virtual / override), Exo 07 (base)
//     Ton projet Bank : Entities/Courant.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Compte   avec ce qui est commun à tous les comptes :
//           Numero   (string)
//           Solde    (decimal) avec un   private set   (comme demandé dans le PDF)
//           Depot(decimal montant)              => throw si le montant est négatif, sinon Solde += montant
//           virtual Retrait(decimal montant)    => throw si le montant est négatif, sinon Solde -= montant
//     2. Crée une classe   Courant   qui hérite de Compte, avec   LigneCredit   (decimal, throw si > 0 dans le set).
//        Redéfinis Retrait() : si   Solde - montant < LigneCredit   => throw,
//        sinon on laisse le parent faire le retrait avec   base.Retrait(montant);
//     3. Crée une classe   Epargne   qui hérite de Compte, avec   DateDernierRetrait   (DateTime, private set).
//        Redéfinis Retrait() : si   Solde - montant < 0   => throw   Le solde d'un compte épargne ne peut pas être négatif
//        sinon   DateDernierRetrait = DateTime.Now;   puis   base.Retrait(montant);
//     4. Personne ne doit hériter de Courant ni d'Epargne : mets-les en   sealed.
//     5. Mets tout ton code de test dans un   try / catch   qui affiche   ERREUR :   suivi du message.
//     6. Crée   courant   (BE01, LigneCredit -500) : Depot de 100, Retrait de 300. Affiche son numéro et son solde.
//     7. Crée   epargne   (BE02) : Depot de 1000, Retrait de 200. Affiche son numéro, son solde et la date du dernier retrait.
//     8. Fais un Retrait de 5000 sur   epargne.
//     9. Questions en commentaire :
//           a. Depot() est écrite UNE seule fois. Pourquoi elle marche pour Courant ET pour Epargne ?
//           b. Courant et Epargne ne touchent jamais Solde eux-mêmes. Pourquoi   private set   suffit ici ?
//              Dans quel cas il aurait fallu un   protected set ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 10 - Bank : Compte, Courant et Epargne
//     │ BE01 : -200 EUR
//     │ BE02 : 800 EUR
//     │ Dernier retrait : (la date et l'heure de maintenant)
//     │ ERREUR : Le solde d'un compte épargne ne peut pas être négatif
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans Courant et Epargne : on VÉRIFIE la règle, puis on laisse   base.Retrait(montant)   changer le solde.
//     Fais tes classes une par une et relance à chaque fois.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Heritage10;

Console.WriteLine("EXO 10 - Bank : Compte, Courant et Epargne");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓


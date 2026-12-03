// ===================================================================================
//  EXO 03 — Une méthode qui utilise les propriétés
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Écrire une méthode DANS la classe qui se sert des propriétés de son objet.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Classes »
//     Démo : Demo01.Encapsulation/Models/VoiturePublic.cs (la méthode Klaxonner utilise la Marque)
//     Exo 02 : ta classe Personne
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Personne   (Prenom et Age) de l'exo 02.
//     2. Ajoute une méthode public   SePresenter()   qui affiche
//        Bonjour, je m'appelle Léa et j'ai 25 ans   (avec le prénom et l'âge de la personne).
//     3. Crée   personne1   (Léa, 25 ans) et   personne2   (Tom, 30 ans) avec les accolades.
//     4. Appelle   SePresenter()   sur les deux personnes.
//     5. Question en commentaire : comment la méthode sait quel prénom afficher ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Une méthode qui utilise les propriétés
//     │ Bonjour, je m'appelle Léa et j'ai 25 ans
//     │ Bonjour, je m'appelle Tom et j'ai 30 ans
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans la classe, pas besoin d'écrire personne1.Prenom : tu écris directement   Prenom.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe03;
using System.Net.Cache;

Console.WriteLine("EXO 03 - Une méthode qui utilise les propriétés");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

Personne personne1 = new Personne
{
    Prenom = "Léa",
    Age = 25
};

Personne personne2 = new()
{
    Prenom = "Tom",
    Age = 30
};




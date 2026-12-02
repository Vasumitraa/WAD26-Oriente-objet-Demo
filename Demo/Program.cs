

using Demo;

Chat chat = new Chat
{
    // J'ai accédé aux propriété du chat
    TaillePoile = 5,
    TailleQueu = 10,


    // J'ai accédé aux propriété de l'animal
    Taille = 50,
    Poids = 5,
    Espece = "Feliscatus", // Nom latin de l'espèce du chat
    Age = 7
};


Animal animal = new()
{
    Taille = 5,
    Age = 10,
    Espece = "Marin",
    Poids = 15
};

animal.Crier();

Console.WriteLine();

chat.Crier();
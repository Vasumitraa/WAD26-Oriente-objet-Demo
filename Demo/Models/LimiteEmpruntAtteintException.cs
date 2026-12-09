namespace Demo.Models;

// crée votre exception personnalisée
// MemberId => Identifiant du membre 
// Limite => Limite qu'on peut emprunter
// NombreActuel => nombre de livre.s emprunté.s acutellement

// besoin du "step by step" pour intégrer
internal class LimiteEmpruntAtteintException : BibliothequeException
{
    public int MemberId { get; } //  { get; } = Accès sans modifications
    public int Limite { get; }
    public int NombreActuel { get; }

    public LimiteEmpruntAtteintException(int memberId, int limite, int nombreActuel) // où définir la limite ? 
        : base(Message(memberId, limite, nombreActuel))
    {
        MemberId = memberId;
        Limite = limite;
        NombreActuel = nombreActuel;
    }
    private static string Message(int memberId, int limite, int nombreActuel)
    {
        return $"la limite d'emprunt du membre {memberId} de {limite} livres a été atteinte.";
    }
}

namespace Demo06.Polymorphisme.Models;

internal class Student : Person
{
    public double YearResult { get; set; }
    public int NbAbsence { get; private set; }

    public void AddAbsence()
    {
        NbAbsence++;
    }

    public override string ToString()
    {
        return $"{FirstName[0]}. {LastName} avec une moyenne de {YearResult} !";
    }
}

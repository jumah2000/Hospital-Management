using Hopital_Management.Helper;

namespace Hopital_Management.Domain;

public class Doctor : Person
{
    public Doctor(string name, string age)
    {
        Name = name;
        Age = int.Parse(age);
        Id = Utils.GenerateId("DOC");
    }
}

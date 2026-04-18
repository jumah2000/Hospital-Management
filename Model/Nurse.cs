using Hopital_Management.Domain;
using Hopital_Management.Helper;

namespace Hopital_Management.Model;

public class Nurse : Person
{
    public Nurse(string name, string age)
    {
        Name = name;
        Age = int.Parse(age);
        Id = Utils.GenerateId("NUR");
    }
}
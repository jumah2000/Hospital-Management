using Hopital_Management.Domain;
using Hopital_Management.Enums;
using Hopital_Management.Helper;
using Enum = Hopital_Management.Enums.Enum;

namespace Hopital_Management.Model;

public class Patient : Person
{
    public Enum.BloodGroup BloodGroup { get; set; }

    public Patient(string name, string age, Enum.BloodGroup bloodGroup)
    {
        Name = name;
        Age = int.Parse(age);
        BloodGroup = bloodGroup;
        Id = Utils.GenerateId("PAT");
    }
}
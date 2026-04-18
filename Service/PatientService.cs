using Hopital_Management.Model;
using Enum = Hopital_Management.Enums.Enum;

namespace Hopital_Management.Service;

public static class PatientService
{
   private static List<Patient> _patients = new List<Patient>();
// create
   public static void AddPatient(string name, string age, Enum.BloodGroup bloodGroup)
   {
      var patient = new Patient(name, age, bloodGroup);
      _patients.Add(patient);
   }
// read by id
   public static Patient GetPatientById(string id)
   {
      return _patients.FirstOrDefault(p => p.Id == id);
   }
// read all
public static List<Patient> GetAllPatients()
   {
      return _patients; 
   }
// update
   public static void UpdatePatient(string id, string name, string age)
   {
      var patient = GetPatientById(id);
      if (patient != null)
      {
         patient.Name = name;
         patient.Age = int.Parse(age);
         
      }
   } 
// Delete
   public static bool DeletePatient(string id)
   {
      var patient = GetPatientById(id);
      if (patient != null)
      {
         _patients.Remove(patient);
         return true;
      }
      return false;
   }
}
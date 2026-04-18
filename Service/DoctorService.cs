using Hopital_Management.Auth;
using Hopital_Management.Domain;

namespace Hopital_Management.Service;

public static class DoctorService
{
    private static List<Doctor> _doctors = new List<Doctor>();

// create    
    public static void AddDoctor(string name, string age)
    {
      var doctor = new Doctor(name, age);
      _doctors.Add(doctor);
    }
 //  read by id
 public static Doctor GetDoctorById(string id)
    {
      return _doctors.FirstOrDefault(x => x.Id == id);
    }
 // read all
 public static List<Doctor> GetAllDoctors() 
   {
     return _doctors;
   }
 // update 
 public static void UpdateDoctor(string id, string name, string age)
 {
   var doctor = GetDoctorById(id);
   if (doctor != null)
   {
     doctor.Name = name;
     doctor.Age = int.Parse(age);
   }
 }
 // delete
 public static bool DeleteDoctor(string id)
 {
   var doctor = GetDoctorById(id);
   if (doctor != null)
   {
     _doctors.Remove(doctor);
     return true; 
   }
   return false;
 }
 
}
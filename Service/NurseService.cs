using Hopital_Management.Auth;
using Hopital_Management.Model;

namespace Hopital_Management.Service;

public static class NurseService
{
    private static List<Nurse> _nurses = new List<Nurse>();
// create  
    public static void AddNurse(string name, string age)
    {
        var nurse = new Nurse(name, age);
        _nurses.Add(nurse);
    }
 // read by id
 public static Nurse GetNurseById(string id)
 {
  return _nurses.FirstOrDefault(x => x.Id == id);   
 }
 // read all
 public static List<Nurse> GetAllNurses()
 {
     return _nurses;
 }
 // update
 public static void UpdateNurse(string id, string name, string age)
 {
     var nurse = GetNurseById(id);
     if (nurse != null)
     {
         nurse.Name = name;
         nurse.Age = int.Parse(age);
     }
 }

 public static bool DeleteNurse(string id)
 {
     var nurse = GetNurseById(id);
     if (nurse != null)
     {
         _nurses.Remove(nurse);
         return true;
     }
     return false;
 }
}
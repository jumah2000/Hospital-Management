using Hopital_Management.Auth;
using Hopital_Management.Service;
using Enum = Hopital_Management.Enums.Enum;

namespace Hopital_Management.Handlers;

public static class MenuHandler
{
  public static void Start()
  {
//Ask the user to enter Admin Credentials
    Console.Clear();
    Console.Write("Enter Admin ID: ");
    var adminId = Console.ReadLine();
    Console.Write("Enter Password: ");
    var password = Console.ReadLine();


    //Validate the admin credential using the service layer
    if (Admin.ValidateAdmin(adminId, password))
    {
      Console.WriteLine("Login successful!");
      Console.WriteLine("Press any key to continue...");
      Console.ReadKey();
    }
    else
    {
      Console.WriteLine("Invalid Admin credentials!");
      Console.WriteLine("Press any key to continue...");
      Console.ReadKey();
      return;

      //Go back to ask for credentials
    }

    bool running = true;
    while (running)
    {
      Console.Clear();
      Console.WriteLine("===================================================");
      Console.WriteLine("================HOSPITAL MANAGEMENT================");
      Console.WriteLine("===================================================");
      Console.WriteLine("\n1. Patient\n2. Doctor\n3. Nurse\n4. Exit");
      Console.Write("Select an option: ");
      var choice = Console.ReadLine();
      switch (choice)
      {
        case "1":
          PatientMenu();
          break;
        case "2":
          DoctorMenu();
          break;
        case "3":
          NurseMenu();
          break;
        case "4":
          Console.WriteLine("Thanks for using the Hopital Management System!");
          running = false;
          break;
        default:
          Console.WriteLine("Invalid choice");
          Console.WriteLine("Press any key to continue...");
          Console.ReadKey();
          break;
      }
    }

    void PatientMenu()
    {
      bool isRunning = true;
      while (isRunning)
      {
        Console.Clear();
        Console.WriteLine("==========PATIENT MENU=============");
        Console.WriteLine("\n1. Add Patient\n2. Get Patient By Id\n3. View All Patient\n4. Update Patient\n5. Delete Patient\n6. Back ");
        Console.Write("Select an option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
          //Add Patient
          case "1":
            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            Console.Write("Enter age: ");
            var ageInput = Console.ReadLine();

            Console.WriteLine("Select BloodGroup:\n1. A\n2. B\n3. AB\n4. O");
            var bloodGroupChoice = Console.ReadLine();
            Enum.BloodGroup bloodGroup;
            switch (bloodGroupChoice)
            {
              case "1":
                bloodGroup = Enum.BloodGroup.A;
                break;
              case "2":
                bloodGroup = Enum.BloodGroup.B;
                break;
              case "3":
                bloodGroup = Enum.BloodGroup.AB;
                break;
              case "4":
                bloodGroup = Enum.BloodGroup.O;
                break;
              default:
                Console.WriteLine("Invalid BloodGroup input. Try again.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                continue;
            }
            //Add the patient using the service layer

            Console.WriteLine("\n=========NEW Patient INCOMING===== ");
            PatientService.AddPatient(name, ageInput, bloodGroup);
            Console.WriteLine("Patient added successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "2":
            Console.Clear();
            Console.WriteLine("=========FETCHING PATIENT BY ID========= ");
            Console.Write("Enter patient ID: ");
            var id = Console.ReadLine();
            var patient = PatientService.GetPatientById(id);
            if (patient != null)
            {
              Console.WriteLine(
                $"Patient found\nName: {patient.Name}\nAge: {patient.Age}\nBloodGroup: {patient.BloodGroup}\nId: {patient.Id}");
            }
            else
            {
              Console.WriteLine("Patient not found.");
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "3":
            // view all patient
            Console.Clear();
            Console.WriteLine("======RETRIEVING ALL REGISTERED PATIENT=======");
            var allPatient = PatientService.GetAllPatients();
            if (allPatient.Count == 0)
            {
              Console.WriteLine("No Patient available.");
            }
            else
            {
              foreach (var p in allPatient)
              {
                Console.WriteLine($"\nName: {p.Name}.\nAge: {p.Age}.\nBloodGroup: {p.BloodGroup}.\nID: {p.Id}.");
              }
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "4":
            //update
            Console.Clear();
            Console.Write("Enter patient ID: ");
            var updateId = Console.ReadLine();
            Console.WriteLine("========UPDATING PATIENT========= ");

            Console.Write("Enter new name: ");
            var newName = Console.ReadLine();

            Console.Write("Enter new age: ");
            var newAge = Console.ReadLine();

            PatientService.UpdatePatient(updateId, newName, newAge);
            Console.WriteLine("Patient updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "5":
            //Delete Patient
            Console.Clear();
            Console.Write("Enter ID to delete: ");
            var deleteId = Console.ReadLine();
            Console.WriteLine("=======DELETING Patient RECORD======= ");
            if (PatientService.DeletePatient(deleteId))
            {
              Console.WriteLine("\nPatient deleted successfully!");
            }
            else
            {
              Console.WriteLine("\nPatient not found.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "6":
            isRunning = false;
            continue;
          default:
            Console.WriteLine("Invalid option. Try again.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        }
      }
    }

    void DoctorMenu()
    {
      bool isRunning = true;
      while (isRunning)
      {
        Console.Clear();
        Console.WriteLine("==========DOCTOR MENU=============");
        Console.WriteLine("\n1. Add Doctor\n2. Get Doctor By Id\n3. View All Doctors\n4. Update Doctor\n5. Delete Doctor\n6. Return to Main Menu ");
        Console.Write("Select an option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
          //Add Doctor
          case "1":
            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            Console.Write("Enter age: ");
            var ageInput = Console.ReadLine();

            //Add the Doctor using the service layer

            Console.WriteLine("\n=========NEW DOCTOR INCOMING===== ");
            DoctorService.AddDoctor(name, ageInput);
            Console.WriteLine("Doctor added successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "2":
            // get doctor by id
            Console.Clear();
            Console.WriteLine("=========FETCHING Doctor BY ID========= ");
            Console.Write("Enter Doctor ID: ");
            var id = Console.ReadLine();
            var doctor = DoctorService.GetDoctorById(id);
            if (doctor != null)
            {
              Console.WriteLine($"Doctor found\nName: {doctor.Name}\nAge: {doctor.Age}\nId: {doctor.Id}");
            }
            else
            {
              Console.WriteLine("Doctor not found.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "3":
            // view all Doctor
            Console.Clear();
            Console.WriteLine("======RETRIEVING ALL REGISTERED DOCTOR=======");
            var allDoctor = DoctorService.GetAllDoctors();
            if (allDoctor.Count == 0)
            {
              Console.WriteLine("No doctor available.");
            }
            else
            {
              foreach (var d in allDoctor)
              {
                Console.WriteLine($"\nName: {d.Name}.\nAge: {d.Age}.\nID: {d.Id}.");
              }
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "4":
            //update
            Console.Clear();
            Console.Write("Enter Doctor ID to Update: ");
            var updateId = Console.ReadLine();
            Console.WriteLine("========UPDATING DOCTOR========= ");

            Console.Write("Enter new name: ");
            var newName = Console.ReadLine();

            Console.Write("Enter new age: ");
            var newAge = Console.ReadLine();

            DoctorService.UpdateDoctor(updateId, newName, newAge);
            Console.WriteLine("Doctor updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "5":
            //Delete Doctor
            Console.Clear();
            Console.Write("Enter ID to delete: ");
            var deleteId = Console.ReadLine();
            Console.WriteLine("=======DELETING DOCTOR RECORD======= ");
            if (DoctorService.DeleteDoctor(deleteId))
            {
              Console.WriteLine("\nDoctor deleted successfully!");
            }
            else
            {
              Console.WriteLine("\nDoctor not found.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "6":
            isRunning = false;
            continue;
          default:
            Console.WriteLine("Invalid option. Try again.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        }
      }
    }

    void NurseMenu()
    {
      bool isRunning = true;
      while (isRunning)
      {
        Console.Clear();
        Console.WriteLine("==========NURSE MENU=============");
        Console.WriteLine(
          "\n1. Add Nurse\n2. Get Nurse By Id\n3. View All Nurses\n4. Update Nurse\n5. Delete Nurse\n6.Main Menu ");
        Console.Write("Select an option: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
          //Add Nurse
          case "1":
            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            Console.Write("Enter age: ");
            var ageInput = Console.ReadLine();

            //Add the Nurse using the service layer

            Console.WriteLine("\n=========NEW Nurse INCOMING===== ");
            NurseService.AddNurse(name, ageInput);
            Console.WriteLine("Nurse added successfully!");
            break;
          case "2":
            // get Nurse by id
            Console.Clear();
            Console.WriteLine("=========FETCHING Nurse BY ID========= ");
            Console.Write("Enter Nurse ID: ");
            var id = Console.ReadLine();
            var nurse = NurseService.GetNurseById(id);
            if (nurse != null)
            {
              Console.WriteLine($"Nurse found\nName: {nurse.Name}\nAge: {nurse.Age}\nId: {nurse.Id}");
            }
            else
            {
              Console.WriteLine("Nurse not found.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "3":
            // view all Nurse
            Console.Clear();
            Console.WriteLine("======RETRIEVING ALL REGISTERED NURSE=======");
            var allNurses = NurseService.GetAllNurses();
            if (allNurses.Count == 0)
            {
              Console.WriteLine("No Nurse available.");
            }
            else
            {
              foreach (var n in allNurses)
              {
                Console.WriteLine($"\nName: {n.Name}.\nAge: {n.Age}.\nID: {n.Id}.");
              }
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "4":
            //update
            Console.Clear();
            Console.Write("Enter Nurse ID to Update: ");
            var updateId = Console.ReadLine();
            Console.WriteLine("========UPDATING Nurse========= ");

            Console.Write("Enter new name: ");
            var newName = Console.ReadLine();

            Console.Write("Enter new age: ");
            var newAge = Console.ReadLine();

            NurseService.UpdateNurse(updateId, newName, newAge);
            Console.WriteLine("Nurse updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "5":
            //Delete Nurse
            Console.Clear();
            Console.Write("Enter ID to delete: ");
            var deleteId = Console.ReadLine();
            Console.WriteLine("=======DELETING NURSE RECORD======= ");
            if (NurseService.DeleteNurse(deleteId))
            {
              Console.WriteLine("\nNurse deleted successfully!");
            }
            else
            {
              Console.WriteLine("\nNurse not found.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
          case "6":
            isRunning = false;
            continue;
          default:
            Console.WriteLine("Invalid option. Try again.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        }
      }
    }
  }
}
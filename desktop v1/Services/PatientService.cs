using System.Collections.Generic;
using HospitalManagement.Model;
using HospitalManagement.Repositories;
using HospitalManagement.Common;

namespace HospitalManagement.Services
{
    public class PatientService
    {
        // Service = BL. No Console input/output and no SQL here.
        // It only calls the repository functions.
        public static List<Patient> getAllPatients()
        {
            return PatientRepository.GetAll();
        }

        public static List<Patient> getHistory()
        {
            return PatientRepository.GetHistory();
        }

        public static Patient findById(int id)
        {
            return PatientRepository.GetById(id);
        }

        public static List<Patient> searchByName(string name)
        {
            return PatientRepository.GetByName(name);
        }

        public static bool validPatient(Patient p)
        {
            if (p.id <= 0 || p.age < 0 || p.age > 130)
                return false;
            if (!FileHelper.validText(p.name) || !FileHelper.validText(p.disease))
                return false;
            return true;
        }

        public static string addPatient(Patient p)
        {
            if (!validPatient(p))
                return "Invalid record. Check ID, age, name and disease.";
            if (PatientRepository.GetAll().Count >= 100)
                return "System full: maximum 100 patients.";
            if (findById(p.id) != null)
                return "This patient ID already exists.";

            if (PatientRepository.Create(p))
            {
                PatientRepository.CreateHistory(p);
                return "Patient added and saved.";
            }
            return "Could not save the patient.";
        }

        public static string updatePatient(Patient updated)
        {
            Patient stored = findById(updated.id);
            if (stored == null)
                return "Patient not found.";
            if (!validPatient(updated))
                return "Invalid record. Check age, name and disease.";

            if (PatientRepository.Update(updated))
                return "Patient updated and saved.";
            return "Could not update the patient.";
        }

        public static string selfUpdate(int id, string name, int age)
        {
            Patient stored = findById(id);
            if (stored == null)
                return "Patient record not found.";
            // Keep the stored diagnosis; patients only change name and age.
            Patient updated = new Patient(id, name, age, stored.disease);
            return updatePatient(updated);
        }

        public static string deletePatient(int id)
        {
            if (PatientRepository.Delete(id))
            {
                UserService.removePatientAccount(id);
                return "Patient and linked account deleted.";
            }
            return "Patient not found.";
        }
    }
}

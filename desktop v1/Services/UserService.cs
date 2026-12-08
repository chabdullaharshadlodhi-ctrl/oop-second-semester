using HospitalManagement.Model;
using HospitalManagement.Repositories;
using HospitalManagement.Common;

namespace HospitalManagement.Services
{
    public class UserService
    {
        public static MUser signIn(string name, string password)
        {
            MUser user = UserRepository.GetByName(name);
            if (user != null && user.password == password)
                return user;
            return null;
        }

        public static string signUp(MUser user)
        {
            if (!FileHelper.validText(user.name) || !FileHelper.validText(user.password))
                return "Username/password cannot be blank or contain commas.";
            if (user.role != "Patient")
                return "Sign-up creates patient accounts only.";
            if (PatientService.findById(user.patientId) == null)
                return "Ask the admin to add your patient record first.";
            if (UserRepository.GetByName(user.name) != null)
                return "Username already exists.";
            if (UserRepository.GetByPatientId(user.patientId) != null)
                return "This patient already has an account.";

            if (UserRepository.Create(user))
                return "Account created. You can now sign in.";
            return "Could not create the account.";
        }

        public static void removePatientAccount(int id)
        {
            UserRepository.DeleteByPatientId(id);
        }
    }
}

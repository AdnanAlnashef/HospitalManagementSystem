using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.IRepository
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        void PatientDischarge(int id);
        void PatientAdmission(int id);
        List<Patient> DisplayPatientsWithDate(DateTime from, DateTime to);
        List<Treatment> DisplayAllTreatmentsForPatient(int id);
        int CountPatientsInDepartmentAndDate(int departmentId, DateTime from, DateTime to);
    }
}

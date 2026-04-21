using HospitalManagementSystem.Confing;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.IRepository;

namespace HospitalManagementSystem.Repository
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(string path) : base(path)
        {

        }

        public void PatientDischarge(int id)
        {
            var items = GetAll();

            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                Console.WriteLine("Patient not found");
                return;
            }

            if (item is InternalPatient inPatient)
            {
                inPatient.DisCharged = true;
                inPatient.DischargedDate = DateTime.Now;

                Save(items);
            }
            else
            {
                Console.WriteLine("Patient is not internal");
                return;
            }
        }

        public void PatientAdmission(int id)
        {
            var items = GetAll();
            var index = items.FindIndex(x => x.Id == id);

            if (index == -1)
            {
                Console.WriteLine("The patient not found");
                return;
            }

            var item = items.FirstOrDefault(x => x.Id == id);
            if (item is ExternalPatient exPatient)
            {
                exPatient.Admission = true;

                Save(items);
            }
            else
            {
                Console.WriteLine("The patient not is ExternalPatient");
                return;
            }
        }

        public List<Patient> DisplayPatientsWithDate(DateTime from, DateTime to)
        {
            var patients = GetAll();

            var patientsForDate = new List<Patient>();

            foreach(var pat in patients)
            {
                foreach(var tre in pat.Treatments)
                {
                    if (tre.Date >= from && tre.Date <= to)
                    {
                        patientsForDate.Add(pat);
                        break;
                    }
                }
            }

            return patientsForDate;
        }

        public List<Treatment> DisplayAllTreatmentsForPatient(int id)
        {
            var patient = GetById(id);

            if (patient is null)
            {
                Console.WriteLine("This patient not found");
                return null;
            }

            return patient.Treatments;
        }

        public int CountPatientsInDepartmentAndDate(int departmentId, DateTime from, DateTime to)
        {
            var patients = GetAll();
            int count = 0;

            IDepartmentRepository departmentRepository = new DepartmentRepository(PathConfing.DepartmentFile);
            var dep = departmentRepository.GetById(departmentId);

            foreach (var pat in patients)
            {
                foreach (var tre in pat.Treatments)
                {
                    if (tre is InternalTreatment treatment)
                        if (treatment.Department == dep && tre.Date >= from && tre.Date <= to)
                        {
                            count++;
                            break;
                        }
                }
            }

            return count;
        }
    }
}

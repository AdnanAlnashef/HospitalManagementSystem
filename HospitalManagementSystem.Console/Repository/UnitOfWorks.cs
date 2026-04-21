using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagementSystem.Confing;
using HospitalManagementSystem.Repository.IRepository;

namespace HospitalManagementSystem.Repository
{
    public class UnitOfWorks : IUnitOfWorks
    {
        public IDoctorRepository Doctors { get; }

        public IPatientRepository Patients { get; }

        public ITreatmentRepository Treatments { get; }

        public IDepartmentRepository Departments { get; }


        public UnitOfWorks()
        {
            Doctors = new DoctorRepository(PathConfing.DoctorFile);
            Patients = new PatientRepository(PathConfing.PatientFile);
            Treatments = new TreatmentRepository(PathConfing.TreatmentFile);
            Departments = new DepartmentRepository(PathConfing.DepartmentFile);
        }
    }
}

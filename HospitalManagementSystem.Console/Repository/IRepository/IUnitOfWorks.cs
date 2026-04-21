using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Repository.IRepository
{
    public interface IUnitOfWorks
    {
        IDoctorRepository Doctors { get; }
        IPatientRepository Patients { get; }
        ITreatmentRepository Treatments { get; }
        IDepartmentRepository Departments { get; }
    }
}

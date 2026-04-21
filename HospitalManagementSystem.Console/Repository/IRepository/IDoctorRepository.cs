using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.IRepository
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        void InstallationTraineeDoctor(int id);
        int CountOfCertifiedDoctors();
    }
}

using HospitalManagementSystem.Confing;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.IRepository;
using SharedProject.cs.Models;

namespace HospitalManagementSystem.Repository
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(string path) : base(path)
        {

        }
    }
}

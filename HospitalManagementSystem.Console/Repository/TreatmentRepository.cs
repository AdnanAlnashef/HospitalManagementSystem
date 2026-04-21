using HospitalManagementSystem.Confing;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.IRepository;

namespace HospitalManagementSystem.Repository
{
    public class TreatmentRepository : GenericRepository<Treatment>, ITreatmentRepository
    {
        public TreatmentRepository(string path) : base(path)
        {

        }
    }
}

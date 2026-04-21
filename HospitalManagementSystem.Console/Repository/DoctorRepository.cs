using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagementSystem.Confing;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Models.Enums;
using HospitalManagementSystem.Repository.IRepository;

namespace HospitalManagementSystem.Repository
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(string path) : base(path)
        {

        }

        public void InstallationTraineeDoctor(int id)
        {
            var doctor = GetById(id);

            if (doctor is null)
            {
                Console.WriteLine("This doctor not found");
                return;
            }

            if (doctor is TraineeDoctor trainee)
            {
                Delete(id);

                CertifiedDoctor doc = new CertifiedDoctor
                {
                    Id = trainee.Id,
                    Name = trainee.Name,
                    DateOfBarth = trainee.DateOfBarth,
                    Address = trainee.Address,
                    DateOfEmployment = DateTime.Now,
                    Type = DoctorType.CertifiedDoctor,
                    BaseSalary = trainee.BaseSalaryReference
                };

                Add(doc);
            }
            else
            {
                Console.WriteLine("This doctor not is Trainee");
            }
        }

        public int CountOfCertifiedDoctors()
        {
            var doctors = GetAll();

            var count = doctors.Count(x => x.Type == DoctorType.CertifiedDoctor);

            return count;
        }
    }
}

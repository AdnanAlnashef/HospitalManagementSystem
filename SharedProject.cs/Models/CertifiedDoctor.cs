using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class CertifiedDoctor : Doctor
    {
        public DateTime DateOfEmployment { get; set; }
        public double BaseSalary { get; set; }
    }
}

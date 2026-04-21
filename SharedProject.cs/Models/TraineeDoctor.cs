using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class TraineeDoctor : Doctor
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double BaseSalaryReference { get; set; }
    }
}

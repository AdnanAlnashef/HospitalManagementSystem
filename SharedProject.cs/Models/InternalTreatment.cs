using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedProject.cs.Models;

namespace HospitalManagementSystem.Models
{
    public class InternalTreatment : Treatment
    {
        public Department Department { get; set; }
        public List<Doctor> Doctors { get; set; }
    }
}

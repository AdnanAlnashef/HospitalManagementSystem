using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class ExternalPatient : Patient
    {
        public bool Admission { get; set; } = false;
    }
}

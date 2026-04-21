using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedProject.cs.Models;

namespace HospitalManagementSystem.Models
{
    public class InternalPatient : Patient
    {
        public DateTime DischargedDate { get; set; }
        public bool DisCharged { get; set; } = false;
    }
}

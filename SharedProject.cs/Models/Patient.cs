using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SharedProject.cs.Models.Enums;

namespace HospitalManagementSystem.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(InternalPatient), "InternalPatient")]
    [JsonDerivedType(typeof(ExternalPatient), "ExternalPatient")]
    public class Patient : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<Treatment> Treatments { get; set; }
        public PatientType Type { get; set; }
    }
}

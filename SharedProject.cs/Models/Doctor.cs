using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using HospitalManagementSystem.Models.Enums;

namespace HospitalManagementSystem.Models
{

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(CertifiedDoctor), "CertifiedDoctor")]
    [JsonDerivedType(typeof(TraineeDoctor), "TraineeDoctor")]
    [JsonDerivedType(typeof(ContractedDoctor), "ContractedDoctor")]
    public class Doctor : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBarth { get; set; }
        public DoctorType Type { get; set; }
        public List<Treatment> Treatments { get; set; }
    }
}

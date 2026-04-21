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
    [JsonDerivedType(typeof(InternalTreatment), "InternalTreatment")]
    [JsonDerivedType(typeof(ExternalTreatment), "ExternalTreatment")]
    public class Treatment : BaseEntity
    {
        public DateTime Date { get; set; }
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public double Cost { get; set; }
        public TreatmentType Type { get; set; }
    }
}

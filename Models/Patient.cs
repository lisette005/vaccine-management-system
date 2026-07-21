using System; 
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema; 
namespace VaccineManagement.Models
{
    
    public class Patient
    {
        // Primary key of the patient
        public int Id { get; set; }

        // Name of the patient, required field
        [Required]
        public string Name { get; set; }

        // Foreign key referring to the Vaccine entity
        [ForeignKey("Vaccine")]
        public int VaccineId { get; set; }

        // Navigation property to access the associated Vaccine
        public Vaccine Vaccine { get; set; }

        // Date and time of the first dose
        public DateTime FirstDose { get; set; }

        // Date and time of the second dose
        public DateTime? SecondDose { get; set; }
    }
}




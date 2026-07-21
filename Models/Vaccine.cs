namespace VaccineManagement.Models
{
    using System.ComponentModel.DataAnnotations; 

    
    public class Vaccine
    {
        // Primary key of the vaccine
        [Key]
        public int Id { get; set; }

        // Name of the vaccine
        public string Name { get; set; }

        // Number of doses required ]
        public int DosesRequired { get; set; }

        // Number of days between doses
        public int? DaysBetweenDoses { get; set; }

        // Total number of doses received 
        public int TotalDosesReceived { get; set; }

        // Total number of doses left, had to add this property
        public int TotalDosesLeft { get; set; } 

        
        public Vaccine() { }

        // Constructor to initialize a new vaccine with values
        public Vaccine(string name, int dosesRequired, int totalDosesReceived, int? daysBetweenDoses = null)
        {
            Name = name;
            DosesRequired = dosesRequired;
            TotalDosesReceived = totalDosesReceived;
            DaysBetweenDoses = daysBetweenDoses;
            TotalDosesLeft = totalDosesReceived;
        }
    }
}




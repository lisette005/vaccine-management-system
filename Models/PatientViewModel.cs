using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;   // <-- add this
using System.Collections.Generic;
using System.Linq;

namespace VaccineManagement.Models
{
    public class PatientViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please choose a vaccine")]
        public int? VaccineId { get; set; }   // nullable so [Required] can trigger

        [ValidateNever]                      // <-- tell MVC not to validate this, this fixed my long term goal
        public IEnumerable<SelectListItem>? Vaccines { get; set; }
            = Enumerable.Empty<SelectListItem>();          // <-- initialize to non-null
    }
}







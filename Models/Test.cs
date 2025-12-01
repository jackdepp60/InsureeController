using System;
using System.ComponentModel.DataAnnotations;

namespace InsureeController.Models
{
    public class Insuree
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name is required.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [Display(Name = "Email")]
        public string EmailAddress { get; set; } = null!;

        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Car Year is required.")]
        [Display(Name = "Car Year")]
        public int CarYear { get; set; }

        [Required(ErrorMessage = "Car Make is required.")]
        [Display(Name = "Car Make")]
        public string CarMake { get; set; } = null!;

        [Required(ErrorMessage = "Car Model is required.")]
        [Display(Name = "Car Model")]
        public string CarModel { get; set; } = null!;

        [Required(ErrorMessage = "Speeding Tickets is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Speeding Tickets must be 0 or higher.")]
        [Display(Name = "Speeding Tickets")]
        public int? SpeedingTickets { get; set; } // nullable to fix "" invalid error

        [Required(ErrorMessage = "DUI selection is required.")]
        public bool DUI { get; set; }

        [Required(ErrorMessage = "Coverage Type is required.")]
        public string CoverageType { get; set; } = null!;

        public decimal Quote { get; set; } // Automatic Calculation
    }
}

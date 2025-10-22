using System;
using System.ComponentModel.DataAnnotations;

namespace CareerMentors.BL.Entities
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Motivation Letter")]
        public string? Motivation { get; set; }

        [Required]
        [Display(Name = "Job ID")]
        public int JobId { get; set; }

        [Display(Name = "CV File")]
        public string? CvFilePath { get; set; }

        // Navigation property for the associated job
        public Job? Job { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerMentors.BL.Entities
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Job Title")]
        public string? JobTitle { get; set; }

        [Required]
        public string? Company { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required]
        public string? Location { get; set; }

        [DataType(DataType.Date)]
        public DateTime PostedDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Minimum Salary")]
        [Range(0, int.MaxValue, ErrorMessage = "Please enter a valid salary")]
        public int MinimumSalary { get; set; }

        [Required]
        [Display(Name = "Maximum Salary")]
        [Range(0, int.MaxValue, ErrorMessage = "Please enter a valid salary")]
        public int MaximumSalary { get; set; }

        [Required]
        [Display(Name = "Job Category")]
        public string? Category { get; set; }

        [Required]
        [Display(Name = "Job Nature")]
        public string? JobNature { get; set; } // e.g., Full Time, Part Time, etc.
    }
}

using System;
using Microsoft.AspNetCore.Builder;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ElevateWorkForceSolutions.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Job Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Company Name")]
        public string Company { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Job Description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        [Display(Name = "Annual Salary")]
        public decimal Salary { get; set; }

        [Required]
        [Display(Name = "Job Type")]
        public string JobType { get; set; } = string.Empty;

        [Display(Name = "Posted Date")]
        public DateTime PostedDate { get; set; } = DateTime.Now;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Required]
        [EmailAddress]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        public string? PostedBy { get; set; } // User ID of who posted the job

        // Foreign key for the user who posted the job
        public string? PostedByUserId { get; set; }

        // Navigation properties
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

        
    }
}


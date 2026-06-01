using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ElevateWorkForceSolutions.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Job> PostedJobs { get; set; } = new List<Job>();
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();


        // Helper property for display
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";

        public string Role { get; set; }
    }

    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Employer = "Employer";
        public const string JobSeeker = "JobSeeker";
    }
}
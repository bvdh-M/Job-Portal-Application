using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForceSolutions.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Job")]
        public int JobId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string ApplicantName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Cover Letter")]
        [DataType(DataType.MultilineText)]
        public string? CoverLetter { get; set; }

        [Display(Name = "Resume File")]
        public string? ResumeFileName { get; set; }

        [Display(Name = "Application Date")]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Applied";

        // Foreign key for applicant user
        public string? ApplicantUserId { get; set; }

        // Navigation properties
        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        // This property is NOT mapped to database - for file upload
        [NotMapped]
        [Display(Name = "Upload Resume")]
        public IFormFile? ResumeFile { get; set; }

        public virtual ICollection<JobApplication> Applications { get; set; }

    }
}

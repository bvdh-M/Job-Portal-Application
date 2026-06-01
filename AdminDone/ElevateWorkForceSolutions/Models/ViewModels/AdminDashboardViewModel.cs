using ElevateWorkForceSolutions.Models;

namespace ElevateWorkForceSolutions.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public List<Job> RecentJobs { get; set; } = new();
        public List<JobApplication> RecentApplications { get; set; } = new();
    }
}
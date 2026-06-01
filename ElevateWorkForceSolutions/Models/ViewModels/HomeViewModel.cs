using System;
namespace ElevateWorkForceSolutions.Models.ViewModels
{
    public class HomeViewModel
    {
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalEmployers { get; set; }
        public int TotalJobseekers { get; set; }
        public int TotalApplications { get; set; }
        public List<Job> RecentJobs { get; set; } = new();
    }
}


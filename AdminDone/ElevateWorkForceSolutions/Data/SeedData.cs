using Microsoft.AspNetCore.Identity;
using ElevateWorkForceSolutions.Models;

namespace ElevateWorkForceSolutions.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles if they don't exist
            string[] roleNames = { UserRoles.Admin, UserRoles.Employer, UserRoles.JobSeeker };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create admin user
            await CreateUserIfNotExists(userManager, "admin@elevateworkforce.com", "Admin@123",
                "System", "Administrator", UserRoles.Admin);

            // Create sample employer
            await CreateUserIfNotExists(userManager, "employer@techcorp.com", "Employer@123",
                "John", "Smith", UserRoles.Employer);

            // Create sample job seeker
            await CreateUserIfNotExists(userManager, "jobseeker@example.com", "JobSeeker@123",
                "Jane", "Doe", UserRoles.JobSeeker);

            // Add sample jobs if none exist
            if (!context.Jobs.Any())
            {
                var employer = await userManager.FindByEmailAsync("employer@techcorp.com");

                var sampleJobs = new List<Job>
                {
                    new Job
                    {
                        Title = "Senior Software Engineer",
                        Company = "TechCorp Solutions",
                        Description = "We are looking for an experienced software engineer to join our dynamic team. You will work on cutting-edge projects using the latest technologies.",
                        Location = "New York, NY",
                        Salary = 120000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-5),
                        IsActive = true,
                        ContactEmail = "hr@techcorp.com",
                        PostedByUserId = employer?.Id
                    },
                    new Job
                    {
                        Title = "Frontend Developer",
                        Company = "Creative Digital Agency",
                        Description = "Join our creative team to build amazing user interfaces and experiences for our clients.",
                        Location = "San Francisco, CA",
                        Salary = 95000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-3),
                        IsActive = true,
                        ContactEmail = "jobs@creativedigital.com",
                        PostedByUserId = employer?.Id
                    },
                    new Job
                    {
                        Title = "Data Analyst",
                        Company = "Analytics Pro",
                        Description = "Analyze complex datasets to provide insights that drive business decisions.",
                        Location = "Chicago, IL",
                        Salary = 75000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-2),
                        IsActive = true,
                        ContactEmail = "careers@analyticspro.com"
                    }
                };

                await context.Jobs.AddRangeAsync(sampleJobs);
                await context.SaveChangesAsync();
            }
        }

        private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager,
            string email, string password, string firstName, string lastName, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    CreatedDate = DateTime.Now,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}

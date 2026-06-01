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

            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            // Define roles to be created
            string[] roleNames = { UserRoles.Admin, UserRoles.Employer, UserRoles.JobSeeker };

            // Create roles if they don't exist
            foreach (var roleName in roleNames)
            {
                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create users if they don't exist
            await CreateUserIfNotExists(userManager, "ismt@gmail.com", "Admin@123",
                "Michael", "Jordan", UserRoles.Admin);

            await CreateUserIfNotExists(userManager, "employer@techworld.com", "Employer@123",
                "Sarah", "Lee", UserRoles.Employer);

            await CreateUserIfNotExists(userManager, "jobseeker@careerhub.com", "JobSeeker@123",
                "David", "Smith", UserRoles.JobSeeker);

            // Seed new sample jobs if none exist
            if (!context.Jobs.Any())
            {
                var employer = await userManager.FindByEmailAsync("employer@techworld.com");

                var sampleJobs = new List<Job>
                {
                    new Job
                    {
                        Title = "DevOps Engineer",
                        Company = "TechWorld",
                        Description = "We are looking for a DevOps Engineer to streamline our development and operational processes.",
                        Location = "Austin, TX",
                        Salary = 150000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-5),
                        IsActive = true,
                        ContactEmail = "hr@techworld.com",
                        PostedByUserId = employer?.Id
                    },
                    new Job
                    {
                        Title = "Frontend Developer",
                        Company = "Creative Studio",
                        Description = "Join our creative studio to work on building responsive and beautiful web applications.",
                        Location = "San Francisco, CA",
                        Salary = 95000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-4),
                        IsActive = true,
                        ContactEmail = "jobs@creativestudio.com",
                        PostedByUserId = employer?.Id
                    },
                    new Job
                    {
                        Title = "Data Scientist",
                        Company = "Data Analytics",
                        Description = "Leverage big data and analytics tools to extract actionable insights and influence business strategy.",
                        Location = "New York, NY",
                        Salary = 120000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-3),
                        IsActive = true,
                        ContactEmail = "careers@dataanalytics.com"
                    },
                    new Job
                    {
                        Title = "Marketing Specialist",
                        Company = "Brand Solutions",
                        Description = "Join our marketing team to develop and execute innovative strategies for brand growth.",
                        Location = "Chicago, IL",
                        Salary = 80000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-6),
                        IsActive = true,
                        ContactEmail = "hr@brandsolutions.com",
                        PostedByUserId = employer?.Id
                    },
                    new Job
                    {
                        Title = "Business Analyst",
                        Company = "Pro Business Group",
                        Description = "Gather and analyze business requirements to improve processes and strategies.",
                        Location = "Los Angeles, CA",
                        Salary = 90000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-2),
                        IsActive = true,
                        ContactEmail = "careers@probusinessgroup.com"
                    },
                    new Job
                    {
                        Title = "Software Engineer",
                        Company = "Innovative Software Solutions",
                        Description = "Work on developing and improving our innovative software applications with cutting-edge technology.",
                        Location = "Seattle, WA",
                        Salary = 105000,
                        JobType = "Full-time",
                        PostedDate = DateTime.Now.AddDays(-1),
                        IsActive = true,
                        ContactEmail = "jobs@innovativesoftware.com",
                        PostedByUserId = employer?.Id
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
                    EmailConfirmed = true,
                    Role = role  // Set the role string here for your model property
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
                else
                {
                    // Log or handle errors if user creation fails
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Failed to create user {email}: {errors}");
                }
            }
            else
            {
                // If user exists but Role property is not set (optional fix)
                if (user.Role != role)
                {
                    user.Role = role;
                    await userManager.UpdateAsync(user);
                }
            }
        }
    }
}
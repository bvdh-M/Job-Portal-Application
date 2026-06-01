using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;
using ElevateWorkForceSolutions.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ElevateWorkForceSolutions.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Admin Dashboard
        public async Task<IActionResult> Index()
        {
            var dashboardData = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalJobs = await _context.Jobs.CountAsync(),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive),
                TotalApplications = await _context.JobApplications.CountAsync(),
                PendingApplications = await _context.JobApplications.CountAsync(ja => ja.ApplicationDate > DateTime.Now.AddDays(-7)),
                RecentJobs = await _context.Jobs
                    .OrderByDescending(j => j.PostedDate)
                    .Take(5)
                    .ToListAsync(),
                RecentApplications = await _context.JobApplications
                    .Include(ja => ja.Job)
                    .OrderByDescending(ja => ja.ApplicationDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboardData);
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            var userViewModels = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserManagementViewModel
                {
                    User = user,
                    Roles = roles.ToList()
                });
            }

            return View(userViewModels);
        }

        // GET: Admin/Jobs
        public async Task<IActionResult> Jobs()
        {
            var jobs = await _context.Jobs
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();
            return View(jobs);
        }

        // GET: Admin/Applications
        public async Task<IActionResult> Applications()
        {
            var applications = await _context.JobApplications
                .Include(ja => ja.Job)
                .OrderByDescending(ja => ja.ApplicationDate)
                .ToListAsync();
            return View(applications);
        }

        // GET: Admin/CreateJob
        public IActionResult CreateJob()
        {
            return View();
        }

        // POST: Admin/CreateJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob([Bind("Title,Description,Company,Location,Salary,JobType,IsActive")] Job job)
        {
            if (ModelState.IsValid)
            {
                job.PostedDate = DateTime.Now;
                job.IsActive = true;
                _context.Add(job);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Job created successfully!";
                return RedirectToAction("Jobs");
            }
            return View(job);
        }

        // GET: Admin/EditJob/5
        public async Task<IActionResult> EditJob(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        // POST: Admin/EditJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, [Bind("Id,Title,Description,Company,Location,Salary,JobType,PostedDate,IsActive")] Job job)
        {
            if (id != job.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(job);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Job updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobExists(job.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Jobs");
            }
            return View(job);
        }

        // POST: Admin/ToggleJobStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobStatus(int jobId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job != null)
            {
                job.IsActive = !job.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Job {(job.IsActive ? "activated" : "deactivated")} successfully!";
            }
            return RedirectToAction("Jobs");
        }

        // POST: Admin/DeleteJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int jobId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job != null)
            {
                // Also delete related applications
                var applications = await _context.JobApplications.Where(ja => ja.JobId == jobId).ToListAsync();
                _context.JobApplications.RemoveRange(applications);

                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Job and related applications deleted successfully!";
            }
            return RedirectToAction("Jobs");
        }

        // POST: Admin/DeleteApplication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteApplication(int applicationId)
        {
            var application = await _context.JobApplications.FindAsync(applicationId);
            if (application != null)
            {
                _context.JobApplications.Remove(application);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Application deleted successfully!";
            }
            return RedirectToAction("Applications");
        }

        // POST: Admin/ToggleUserStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _userManager.UpdateAsync(user);
                TempData["Success"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully!";
            }
            return RedirectToAction("Users");
        }

        // GET: Admin/UserDetails/5
        public async Task<IActionResult> UserDetails(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userViewModel = new UserManagementViewModel
            {
                User = user,
                Roles = roles.ToList()
            };

            return View(userViewModel);
        }

        // POST: Admin/AssignRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(roleName))
            {
                if (!await _userManager.IsInRoleAsync(user, roleName))
                {
                    await _userManager.AddToRoleAsync(user, roleName);
                    TempData["Success"] = $"Role '{roleName}' assigned to user successfully!";
                }
                else
                {
                    TempData["Error"] = $"User already has the '{roleName}' role.";
                }
            }
            return RedirectToAction("Users");
        }

        // POST: Admin/RemoveRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(roleName))
            {
                if (await _userManager.IsInRoleAsync(user, roleName))
                {
                    await _userManager.RemoveFromRoleAsync(user, roleName);
                    TempData["Success"] = $"Role '{roleName}' removed from user successfully!";
                }
                else
                {
                    TempData["Error"] = $"User doesn't have the '{roleName}' role.";
                }
            }
            return RedirectToAction("Users");
        }

        // GET: Admin/Statistics
        public async Task<IActionResult> Statistics()
        {
            var stats = new
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                ActiveUsers = await _userManager.Users.CountAsync(u => u.IsActive),
                TotalJobs = await _context.Jobs.CountAsync(),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive),
                TotalApplications = await _context.JobApplications.CountAsync(),
                ApplicationsThisMonth = await _context.JobApplications.CountAsync(ja => ja.ApplicationDate.Month == DateTime.Now.Month),
                JobsThisMonth = await _context.Jobs.CountAsync(j => j.PostedDate.Month == DateTime.Now.Month),
                UsersThisMonth = await _userManager.Users.CountAsync(u => u.CreatedDate.Month == DateTime.Now.Month)
            };

            return Json(stats);
        }

        // GET: Admin/ExportData
        public async Task<IActionResult> ExportData(string type)
        {
            switch (type?.ToLower())
            {
                case "jobs":
                    var jobs = await _context.Jobs.ToListAsync();
                    return Json(jobs);
                case "applications":
                    var applications = await _context.JobApplications.Include(ja => ja.Job).ToListAsync();
                    return Json(applications);
                case "users":
                    var users = await _userManager.Users.ToListAsync();
                    return Json(users.Select(u => new { u.Id, u.UserName, u.Email, u.FirstName, u.LastName, u.CreatedDate, u.IsActive }));
                default:
                    return BadRequest("Invalid export type");
            }
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.Id == id);
        }
    }
}
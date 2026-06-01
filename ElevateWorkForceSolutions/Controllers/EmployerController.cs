using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;
using Microsoft.AspNetCore.Identity;

namespace ElevateWorkForceSolutions.Controllers
{
    [Authorize(Roles = "Employer,Admin")]
    public class EmployerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Employer/CreateJob
        public IActionResult CreateJob()
        {
            return View();
        }

        // POST: Employer/CreateJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob([Bind("Title,Company,Location,JobType,Salary,Description,IsActive")] Job job)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                job.PostedDate = DateTime.Now;
                job.PostedByUserId = user.Id;  // Important: matches model property name
                // if IsActive was not sent from the form, default to true
                job.IsActive = job.IsActive;

                _context.Add(job);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Job created successfully!";
                return RedirectToAction("MyJobs");
            }
            return View(job);
        }

        // GET: Employer/MyJobs
        public async Task<IActionResult> MyJobs()
        {
            var user = await _userManager.GetUserAsync(User);
            var jobs = await _context.Jobs
                .Where(j => j.PostedByUserId == user.Id)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            return View(jobs);
        }
    }
}

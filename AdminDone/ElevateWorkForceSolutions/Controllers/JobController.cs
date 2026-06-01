using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;
using Microsoft.AspNetCore.Authorization;

namespace ElevateWorkForceSolutions.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Jobs
        public async Task<IActionResult> Index()
        {
            var jobs = await _context.Jobs
                .Where(j => j.IsActive)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();
            return View(jobs);
        }

        // GET: Jobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(m => m.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // GET: Jobs/Create
        [Authorize(Roles = "Admin,Employer")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jobs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Create([Bind("Title,Description,Company,Location,Salary,JobType,IsActive")] Job job)
        {
            if (ModelState.IsValid)
            {
                job.PostedDate = DateTime.Now;
                job.IsActive = true;
                _context.Add(job);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Job created successfully!";

                // Check if user is admin and redirect accordingly
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Jobs", "Admin");
                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            return View(job);
        }

        // GET: Jobs/Edit/5
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Edit(int? id)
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

        // POST: Jobs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Company,Location,Salary,JobType,PostedDate,IsActive")] Job job)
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

                // Check if user is admin and redirect accordingly
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Jobs", "Admin");
                }
                else
                {
                    return RedirectToAction("Index");
                }
            }
            return View(job);
        }

        // GET: Jobs/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // POST: Jobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job != null)
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Job deleted successfully!";
            }

            return RedirectToAction("Jobs", "Admin");
        }

        // GET: Jobs/Apply/5
        public async Task<IActionResult> Apply(int? id)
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

            var application = new JobApplication
            {
                JobId = job.Id,
                Job = job
            };

            return View(application);
        }

        // POST: Jobs/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply([Bind("JobId,ApplicantName,Email,Phone,CoverLetter")] JobApplication application)
        {
            if (ModelState.IsValid)
            {
                application.ApplicationDate = DateTime.Now;
                _context.Add(application);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Application submitted successfully!";
                return RedirectToAction("Index");
            }

            // If we got this far, something failed, redisplay form
            application.Job = await _context.Jobs.FindAsync(application.JobId);
            return View(application);
        }

        // GET: Jobs/Search
        public async Task<IActionResult> Search(string searchTerm, string location, string jobType)
        {
            var jobs = _context.Jobs.Where(j => j.IsActive);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                jobs = jobs.Where(j => j.Title.Contains(searchTerm) ||
                                      j.Description.Contains(searchTerm) ||
                                      j.Company.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(location))
            {
                jobs = jobs.Where(j => j.Location.Contains(location));
            }

            if (!string.IsNullOrEmpty(jobType))
            {
                jobs = jobs.Where(j => j.JobType == jobType);
            }

            var result = await jobs.OrderByDescending(j => j.PostedDate).ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Location = location;
            ViewBag.JobType = jobType;

            return View("Index", result);
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.Id == id);
        }
    }
}
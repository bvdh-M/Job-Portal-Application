using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceSolutions.Data;
using ElevateWorkForceSolutions.Models;

[Authorize(Roles = UserRoles.JobSeeker)]
public class JobSeekerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public JobSeekerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> MyApplications()
    {
        var user = await _userManager.GetUserAsync(User);
        var applications = await _context.JobApplications
            .Include(a => a.Job)
            .Where(a => a.ApplicantUserId == user.Id)
            .OrderByDescending(a => a.ApplicationDate)
            .ToListAsync();

        return View(applications);
    }

    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(user);
    }
}

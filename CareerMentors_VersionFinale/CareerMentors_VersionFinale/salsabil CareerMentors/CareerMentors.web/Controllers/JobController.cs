using CareerMentors.web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CareerMentors.BL;
using CareerMentors.BL.Entities;
using CareerMentors.DAL;
using Microsoft.AspNetCore.Authorization;
using System.IO;

namespace CareerMentors.web.Controllers
{
    [Authorize]
    public class JobController : Controller
    {
        private readonly CareerMentorsDbContext _context;

        public JobController(CareerMentorsDbContext context)
        {
            _context = context;
        }

        // Display all jobs (Index page)
        public IActionResult Index()
        {
            ViewData["Title"] = "Job Listings"; // Ensure this is set explicitly
            var jobs = _context.Jobs.OrderByDescending(j => j.PostedDate).ToList();
            return View(jobs);
        }

        // Show the Post Job form
        public IActionResult PostJob()
        {
            return View();
        }

        // Handle form submission for posting a job
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PostJob(Job job)
        {
            if (ModelState.IsValid)
            {
                if (job.PostedDate == default)
                {
                    job.PostedDate = DateTime.Now;
                }

                // Add the job to the database
                _context.Jobs.Add(job);

                // Save changes to the database
                _context.SaveChanges();

                // Success message
                TempData["SuccessMessage"] = "Job posted successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(job);
        }

        // Find jobs with category filter (FindJob page)
        public IActionResult FindJob(string category)
        {
            // Fetch all jobs, and filter by category if one is selected
            var jobsQuery = _context.Jobs.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                jobsQuery = jobsQuery.Where(j => j.Category == category);
            }

            // Order the results by PostedDate in descending order
            var jobs = jobsQuery.OrderByDescending(j => j.PostedDate).ToList();

            // Pass the filtered job list to the FindJob view
            return View(jobs);
        }

        // Optionally, you could create an action to fetch available categories
        public IActionResult GetCategories()
        {
            var categories = _context.Jobs.Select(j => j.Category).Distinct().ToList();
            return Json(categories);
        }

        // Display the job application form
        [HttpGet]
        public IActionResult ApplyJob(int jobId)
        {
            var job = _context.Jobs.FirstOrDefault(j => j.Id == jobId);
            if (job == null)
            {
                return NotFound("Job not found.");
            }

            var model = new JobApplication
            {
                JobId = jobId,
                Job = job
            };

            return View(model);
        }

        // Handle job application form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyJob(JobApplication application)
        {
            if (ModelState.IsValid)
            {
                // Save the job application
                _context.JobApplications.Add(application);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Your application has been successfully submitted!";
                return RedirectToAction("FindJob");
            }

            // If model validation fails, reload the form
            return View(application);
        }

    }
}

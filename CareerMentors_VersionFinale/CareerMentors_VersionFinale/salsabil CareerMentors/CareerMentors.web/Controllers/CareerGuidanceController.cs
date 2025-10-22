using CareerMentors.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CareerMentors.BL.Entities;
namespace CareerMentors.web.Controllers
{
    [Authorize]
    public class CareerGuidanceController : Controller
    {
        public IActionResult Index() => View();

        // Static pages for each section
        public IActionResult ResumeTips() => View();
        public IActionResult InterviewPrep() => View();
        public IActionResult CareerRoadmaps() => View();
    }
}

using Microsoft.AspNetCore.Mvc;
using ClaimSystem.Models;
using System.Collections.Generic;
namespace ClaimSystem.Controllers
{
    public class CoordinatorController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.SelectedRole = "Coordinator";
            var claims = new List<Claim>
            {
                new Claim{Id=1, Month="July", Year=2025, HoursWorked=40, HourlyRate=150, LecturerName="Dr. Ndlovu", Status="Awaiting Validation"},
                new Claim{Id=2, Month="August", Year=2025, HoursWorked=28, HourlyRate=160, LecturerName="Ms. Patel", Status="Awaiting Validation"},
                new Claim{Id=3, Month="September", Year=2025, HoursWorked=35, HourlyRate=140, LecturerName="Mr. Smith", Status="Awaiting Validation"}
            };
            return View(claims);
        }
        [HttpPost]
        public IActionResult Validate(int id)
        {
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Invalidate(int id)
        {
            return RedirectToAction("Index");
        }
    }
}

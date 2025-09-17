using Microsoft.AspNetCore.Mvc;
using ClaimSystem.Models;
using System.Collections.Generic;
namespace ClaimSystem.Controllers
{
    public class LecturerController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.SelectedRole = "Lecturer";
            var claims = new List<Claim>
            {
                new Claim{Id=1, Month="July", Year=2025, HoursWorked=40, HourlyRate=150, LecturerName="Dr. Ndlovu", Status="Submitted"},
                new Claim{Id=2, Month="August", Year=2025, HoursWorked=32, HourlyRate=160, LecturerName="Dr. Ndlovu", Status="Submitted"},
                new Claim{Id=3, Month="September", Year=2025, HoursWorked=20, HourlyRate=155, LecturerName="Dr. Ndlovu", Status="Submitted"}
            };
            return View(claims);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.SelectedRole = "Lecturer";
            return View();
        }
        [HttpPost]
        public IActionResult Create(Claim claim)
        {
            return RedirectToAction("Index");
        }
    }
}

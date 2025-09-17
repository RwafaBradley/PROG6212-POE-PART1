using Microsoft.AspNetCore.Mvc;
using ClaimSystem.Models;
using System.Collections.Generic;
namespace ClaimSystem.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.SelectedRole = "Manager";
            var claims = new List<Claim>
            {
                new Claim{Id=1, Month="Novemeber", Year=2025, HoursWorked=40, HourlyRate=150, LecturerName="Dr. Ndlovu", Status="Validated"},
                new Claim{Id=2, Month="August", Year=2025, HoursWorked=28, HourlyRate=160, LecturerName="Ms. Patel", Status="Validated"},
                new Claim{Id=3, Month="September", Year=2025, HoursWorked=35, HourlyRate=140, LecturerName="Mr. Smith", Status="Validated"}
            };
            return View(claims);
        }
        [HttpPost]
        public IActionResult Approve(int id)
        {
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Reject(int id)
        {
            return RedirectToAction("Index");
        }
    }
}

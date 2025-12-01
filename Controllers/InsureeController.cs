using InsureeController.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace InsureeController.Controllers
{
    public class InsureeController : Controller
    {
        private readonly InsuranceContext _context;

        public InsureeController(InsuranceContext context)
        {
            _context = context;
        }

        // GET: Insuree/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                decimal quote = 50m;

                int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
                if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

                if (age <= 18) quote += 100m;
                else if (age <= 25) quote += 50m;
                else quote += 25m;

                if (insuree.CarYear < 2000) quote += 25m;
                if (insuree.CarYear > 2015) quote += 25m;

                if (!string.IsNullOrEmpty(insuree.CarMake) && insuree.CarMake.Equals("Porsche", StringComparison.OrdinalIgnoreCase))
                {
                    quote += 25m;
                    if (!string.IsNullOrEmpty(insuree.CarModel) && insuree.CarModel.Equals("911 Carrera", StringComparison.OrdinalIgnoreCase))
                        quote += 25m;
                }

                quote += (decimal)insuree.SpeedingTickets * 10m;

                if (insuree.DUI) quote += quote * 0.25m;
                if (!string.IsNullOrEmpty(insuree.CoverageType) && insuree.CoverageType.Equals("Full", StringComparison.OrdinalIgnoreCase))
                    quote += quote * 0.50m;

                insuree.Quote = quote;

                _context.Add(insuree);
                _context.SaveChanges();

                // Save ID to TempData to highlight in Admin for modal purpose
                TempData["NewInsureeId"] = insuree.Id;

                // Return JSON for modal
                return Json(new { success = true, quote = insuree.Quote });
            }

            return Json(new { success = false });
        }

        // GET: Insuree/Admin
        public IActionResult Admin()
        {
            var insurees = _context.Insurees.ToList();
            ViewBag.NewInsureeId = TempData["NewInsureeId"];
            return View(insurees);
        }
    }
}

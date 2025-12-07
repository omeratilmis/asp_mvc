using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using YourProjectNamespace.Models;

namespace YourProjectNamespace.Controllers
{
    public class InsureeController : Controller
    {
        // Replace 'InsuranceEntities' with your own DbContext name if different
        private InsuranceEntities db = new InsuranceEntities();

        // GET: Insuree
        public ActionResult Index()
        {
            // Shows all insurees (optional for assignment)
            return View(db.Insurees.ToList());
        }

        // GET: Insuree/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Calculate quote before saving to database
                insuree.Quote = CalculateQuote(insuree);

                db.Insurees.Add(insuree);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insuree/Admin
        // Shows all issued quotes to the administrator
        public ActionResult Admin()
        {
            var insurees = db.Insurees.ToList();
            return View(insurees);
        }

        // Calculates the monthly quote based on the given business rules
        private decimal CalculateQuote(Insuree insuree)
        {
            decimal quote = 50m; // Base monthly quote

            // Calculate age from DateOfBirth
            var today = DateTime.Today;
            int age = today.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            // Age-based pricing
            if (age <= 18)
            {
                // 18 or under
                quote += 100m;
            }
            else if (age >= 19 && age <= 25)
            {
                quote += 50m;
            }
            else if (age >= 26)
            {
                quote += 25m;
            }

            // Car year pricing
            if (insuree.CarYear < 2000)
            {
                quote += 25m;
            }

            if (insuree.CarYear > 2015)
            {
                quote += 25m;
            }

            // Car make and model pricing (Porsche and Porsche 911 Carrera)
            if (!string.IsNullOrWhiteSpace(insuree.CarMake) &&
                insuree.CarMake.Trim().ToLowerInvariant() == "porsche")
            {
                quote += 25m;

                if (!string.IsNullOrWhiteSpace(insuree.CarModel) &&
                    insuree.CarModel.Trim().ToLowerInvariant() == "911 carrera")
                {
                    // Additional amount for Porsche 911 Carrera
                    quote += 25m;
                }
            }

            // Speeding tickets pricing
            quote += insuree.SpeedingTickets * 10m;

            // DUI adjustment (25% increase)
            if (insuree.DUI)
            {
                quote += quote * 0.25m;
            }

            // CoverageType: true = full coverage -> 50% increase
            if (insuree.CoverageType)
            {
                quote += quote * 0.50m;
            }

            return quote;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

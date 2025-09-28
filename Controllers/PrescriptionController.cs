using Microsoft.AspNetCore.Mvc;
using Walgreens.Models;
using System.Linq;

namespace Walgreens.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly PrescriptionContext _context;

        public PrescriptionController(PrescriptionContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Add()
        {
            var prescription = new Walgreens.Models.Prescription();
            return View("AddEdit", prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Walgreens.Models.Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                if (prescription.RequestTime == default)
                    prescription.RequestTime = System.DateTime.Now;

                _context.Prescriptions.Add(prescription);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home", new { id = prescription.PrescriptionId, slug = prescription.Slug });
            }
            return View("AddEdit", prescription);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var prescription = _context.Prescriptions.Find(id);
            if (prescription == null) return NotFound();
            return View("AddEdit", prescription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Walgreens.Models.Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                var existing = _context.Prescriptions.Find(prescription.PrescriptionId);
                if (existing == null) return NotFound();

                existing.MedicationName = prescription.MedicationName;
                existing.FillStatus = prescription.FillStatus;
                existing.Cost = prescription.Cost;

                _context.Prescriptions.Update(existing);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home", new { id = existing.PrescriptionId, slug = existing.Slug });
            }
            return View("AddEdit", prescription);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var prescription = _context.Prescriptions.Find(id);
            if (prescription == null) return NotFound();
            return View(prescription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var prescription = _context.Prescriptions.Find(id);
            if (prescription != null)
            {
                _context.Prescriptions.Remove(prescription);
                _context.SaveChanges();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}

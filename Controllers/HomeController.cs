using Microsoft.AspNetCore.Mvc;
using Walgreens.Models;
using System.Linq;

namespace Walgreens.Controllers
{
    public class HomeController : Controller
    {
        private readonly PrescriptionContext _context;

        public HomeController(PrescriptionContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var prescriptions = _context.Prescriptions.OrderByDescending(p => p.RequestTime).ToList();
            return View(prescriptions);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}

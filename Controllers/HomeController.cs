using EMSRMS.Models;
using EMSRMS.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EMSRMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServiceRequestRepository _repo;

        public HomeController(IServiceRequestRepository repo)
        {
            _repo = repo;
        }

        // HOME – summary of all service requests
        public IActionResult Index()
        {
            var all = _repo.GetAll().ToList();
            ViewBag.Total = all.Count;
            ViewBag.Open = all.Count(r => r.Status == "Logged" || r.Status == "In Progress");
            ViewBag.CriticalOpen = all.Count(r => r.Priority == "Critical" && r.Status != "Completed");
            ViewBag.Completed = all.Count(r => r.Status == "Completed");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

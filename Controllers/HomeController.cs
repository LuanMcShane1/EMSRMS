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
            return View(_repo.GetSummary());
        }

        // Also handles 404s and other error codes (see UseStatusCodePagesWithReExecute)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? code)
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                NotFound = code == StatusCodes.Status404NotFound
            });
        }
    }
}

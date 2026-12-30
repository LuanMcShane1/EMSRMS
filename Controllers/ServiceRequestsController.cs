using EMSRMS.Models;
using EMSRMS.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EMSRMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestRepository _repo;

        public ServiceRequestsController(IServiceRequestRepository repo)
        {
            _repo = repo;
        }

        // LIST – optionally searched and filtered
        public IActionResult Index(string? search, string? status, string? priority)
        {
            return View(new ServiceRequestListViewModel
            {
                Search = search,
                Status = status,
                Priority = priority,
                Requests = _repo.Find(search, status, priority)
            });
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var r = _repo.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        // CREATE
        public IActionResult Create()
        {
            return View(new ServiceRequest { RequestDate = DateTime.Today, Status = "Logged" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            if (!ModelState.IsValid) return View(request);

            request.Id = 0; // the database picks the ID, never the browser
            _repo.Add(request);
            _repo.Save();
            TempData["Message"] = $"Request for {request.EquipmentName} created.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public IActionResult Edit(int id)
        {
            var r = _repo.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ServiceRequest request)
        {
            if (id != request.Id || !_repo.Exists(id)) return NotFound();
            if (!ModelState.IsValid) return View(request);

            _repo.Update(request);
            _repo.Save();
            TempData["Message"] = $"Request for {request.EquipmentName} updated.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var r = _repo.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.Delete(id);
            _repo.Save();
            TempData["Message"] = "Request deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}

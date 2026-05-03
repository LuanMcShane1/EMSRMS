using EMSRMS.Models;
using EMSRMS.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EMSRMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestRepository _repo;

        public ServiceRequestsController(IServiceRequestRepository repo)
        {
            _repo = repo;
        }

        private void SetDropdowns()
        {
            ViewBag.Priorities = new SelectList(new[] { "Low", "Medium", "High", "Critical" });
            ViewBag.Statuses = new SelectList(new[] { "Logged", "In Progress", "Completed", "Deferred" });
        }

        // LIST
        public IActionResult Index()
        {
            return View(_repo.GetAll());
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
            SetDropdowns();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                _repo.Add(request);
                _repo.Save();
                return RedirectToAction(nameof(Index));
            }
            SetDropdowns();
            return View(request);
        }

        // EDIT
        public IActionResult Edit(int id)
        {
            var r = _repo.GetById(id);
            if (r == null) return NotFound();
            SetDropdowns();
            return View(r);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ServiceRequest request)
        {
            if (id != request.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _repo.Update(request);
                _repo.Save();
                return RedirectToAction(nameof(Index));
            }
            SetDropdowns();
            return View(request);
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
            return RedirectToAction(nameof(Index));
        }
    }
}
using EMSRMS.Models;
using Microsoft.EntityFrameworkCore;

namespace EMSRMS.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly AppDbContext _context;

        public ServiceRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        // The filters are added to one query, so the database does the work, not the web server
        public IReadOnlyList<ServiceRequest> Find(string? search = null, string? status = null, string? priority = null)
        {
            IQueryable<ServiceRequest> query = _context.ServiceRequests.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(r => r.EquipmentName.ToLower().Contains(term)
                                         || r.AssetId.ToLower().Contains(term)
                                         || r.Location.ToLower().Contains(term)
                                         || r.AssignedTechnician.ToLower().Contains(term));
            }
            if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
            if (!string.IsNullOrEmpty(priority)) query = query.Where(r => r.Priority == priority);

            return query.OrderByDescending(r => r.RequestDate).ThenByDescending(r => r.Id).ToList();
        }

        public ServiceRequestSummary GetSummary()
        {
            var requests = _context.ServiceRequests;
            return new ServiceRequestSummary(
                Total: requests.Count(),
                Open: requests.Count(r => r.Status == "Logged" || r.Status == "In Progress"),
                CriticalOpen: requests.Count(r => r.Priority == "Critical" && r.Status != "Completed"),
                Completed: requests.Count(r => r.Status == "Completed"));
        }

        public ServiceRequest? GetById(int id) => _context.ServiceRequests.Find(id);

        public bool Exists(int id) => _context.ServiceRequests.Any(r => r.Id == id);

        public void Add(ServiceRequest request) => _context.ServiceRequests.Add(request);

        public void Update(ServiceRequest request) => _context.ServiceRequests.Update(request);

        public void Delete(int id)
        {
            var request = _context.ServiceRequests.Find(id);
            if (request != null) _context.ServiceRequests.Remove(request);
        }

        public void Save() => _context.SaveChanges();
    }
}

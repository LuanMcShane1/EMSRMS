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

        public IEnumerable<ServiceRequest> GetAll() => _context.ServiceRequests.ToList();

        public ServiceRequest GetById(int id) => _context.ServiceRequests.Find(id);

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
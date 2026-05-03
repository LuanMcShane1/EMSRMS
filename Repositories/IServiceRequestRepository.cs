using EMSRMS.Models;

namespace EMSRMS.Repositories
{
    public interface IServiceRequestRepository
    {
        IEnumerable<ServiceRequest> GetAll();
        ServiceRequest GetById(int id);
        void Add(ServiceRequest request);
        void Update(ServiceRequest request);
        void Delete(int id);
        void Save();
    }
}
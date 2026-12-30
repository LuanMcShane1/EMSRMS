using EMSRMS.Models;

namespace EMSRMS.Repositories
{
    public interface IServiceRequestRepository
    {
        /// <summary>Newest first. Any filter left null or empty is ignored.</summary>
        IReadOnlyList<ServiceRequest> Find(string? search = null, string? status = null, string? priority = null);
        ServiceRequestSummary GetSummary();
        ServiceRequest? GetById(int id);
        bool Exists(int id);
        void Add(ServiceRequest request);
        void Update(ServiceRequest request);
        void Delete(int id);
        void Save();
    }
}

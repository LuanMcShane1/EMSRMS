namespace EMSRMS.Models
{
    public class ServiceRequestListViewModel
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public IReadOnlyList<ServiceRequest> Requests { get; set; } = [];

        public bool IsFiltered => !string.IsNullOrWhiteSpace(Search)
                                  || !string.IsNullOrEmpty(Status)
                                  || !string.IsNullOrEmpty(Priority);
    }
}

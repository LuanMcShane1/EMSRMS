namespace EMSRMS.Models
{
    /// <summary>Numbers shown on the home page.</summary>
    public record ServiceRequestSummary(int Total, int Open, int CriticalOpen, int Completed);
}

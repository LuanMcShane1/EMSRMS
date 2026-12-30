namespace EMSRMS.Models
{
    /// <summary>The choices shown in dropdowns. ServiceRequest checks the same values on the server.</summary>
    public static class ServiceRequestOptions
    {
        public static readonly string[] Priorities = ["Low", "Medium", "High", "Critical"];
        public static readonly string[] Statuses = ["Logged", "In Progress", "Completed", "Deferred"];

        /// <summary>Bootstrap badge colour for a priority or status.</summary>
        public static string BadgeClass(string value) => value switch
        {
            "Critical" => "text-bg-danger",
            "High" or "In Progress" => "text-bg-warning",
            "Medium" or "Logged" => "text-bg-primary",
            "Completed" => "text-bg-success",
            _ => "text-bg-secondary"
        };
    }
}

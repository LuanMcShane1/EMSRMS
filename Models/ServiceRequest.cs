using System.ComponentModel.DataAnnotations;

namespace EMSRMS.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Equipment Name")]
        public string EquipmentName { get; set; } = "";

        [Required, StringLength(20)]
        [Display(Name = "Asset ID")]
        public string AssetId { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Location / Building")]
        public string Location { get; set; } = "";

        [Required, StringLength(500)]
        [Display(Name = "Fault Description")]
        public string FaultDescription { get; set; } = "";

        [Required, AllowedValues("Low", "Medium", "High", "Critical", ErrorMessage = "Choose a priority from the list.")]
        [Display(Name = "Priority Level")]
        public string Priority { get; set; } = "";

        [Required]
        [Display(Name = "Request Date")]
        [DataType(DataType.Date)]
        public DateTime RequestDate { get; set; }

        [Required, AllowedValues("Logged", "In Progress", "Completed", "Deferred", ErrorMessage = "Choose a status from the list.")]
        [Display(Name = "Maintenance Status")]
        public string Status { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Assigned Technician")]
        public string AssignedTechnician { get; set; } = "";

        [Required]
        [EmailAddress]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = "";
    }
}

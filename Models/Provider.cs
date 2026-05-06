namespace ProviderAssignmentStarter.Models
{
    public class Provider
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProviderType { get; set; } = string.Empty; // e.g., "Individual", "Organization"
        public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? County { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false; // Soft delete flag
        public DateTime? DeletedDate { get; set; }

        // Navigation property
        public ICollection<License> Licenses { get; set; } = new List<License>();
    }
}

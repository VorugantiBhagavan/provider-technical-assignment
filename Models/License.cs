namespace ProviderAssignmentStarter.Models
{
    public class License
    {
        public int Id { get; set; }
        public int ProviderId { get; set; }
        public string LicenseType { get; set; } = string.Empty; // e.g., "Medical", "Professional"
        public string LicenseNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Active"; // Active, Expired, Suspended, Pending
        public DateTime IssuedDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false; // Soft delete flag
        public DateTime? DeletedDate { get; set; }

        // Navigation property
        public Provider? Provider { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace TollSystemWeb.Models
{
    public class Violation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ViolationType { get; set; } // Example: "Insufficient Balance", "Expired Tag", "Speeding"

        public DateTime IncidentDate { get; set; } = DateTime.Now;

        [Required]
        public decimal FineAmount { get; set; } // Jori-manar poriman

        public bool IsPaid { get; set; } = false; // Jori-mana ki shodh kora hoyeche?

        public string? EvidenceImageURL { get; set; } // CCTV footage ba chobi-r link

        // Relationship: Kon garir jonno violation hoyeche?
        public int VehicleId { get; set; }

    }
}

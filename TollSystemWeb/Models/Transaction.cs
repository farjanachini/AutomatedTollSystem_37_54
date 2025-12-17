using System.ComponentModel.DataAnnotations;

namespace TollSystemWeb.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; } // Koto taka kata holo

        public DateTime TransactionDate { get; set; } = DateTime.Now; // Kokhon holo

        public string Status { get; set; } // Success, Failed, or Pending

        // Relationship: Ei transaction-ta kon garir jonno?
        public int VehicleId { get; set; }
    }
}

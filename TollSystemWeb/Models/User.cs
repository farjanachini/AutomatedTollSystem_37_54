using System.ComponentModel.DataAnnotations;

namespace TollSystemWeb.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; }

        public string Email { get; set; }

        // Navigation Property: Ekta User er onek gulo Vehicle thakte pare
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}

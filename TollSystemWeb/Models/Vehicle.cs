using System.ComponentModel.DataAnnotations.Schema;

namespace TollSystemWeb.Models
{
    public class Vehicle
    {
    
        public int Id { get; set; }
        public string LicensePlate { get; set; } 
        public string DriverName { get; set; }
        public String ETCTagID { get; set; } 
        public decimal Balance { get; set; }
        public string VehicleType { get; set; }
        public string? Description { get; set; }
        public string? BannerImgURL { get; set; }
        public bool DisplayOnHomePage { get; set; }
    }
}

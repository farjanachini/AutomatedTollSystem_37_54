using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TollSystemWeb.Pages
{
    public class TollRatesModel : PageModel
    {
        public class TollRateItem
        {
            public string VehicleType { get; set; }
            public string Rate { get; set; }
        }

        public List<TollRateItem> TollRatesList { get; set; } = new();

        public void OnGet()
        {
            TollRatesList = new List<TollRateItem>
            {
                new TollRateItem { VehicleType = "Motorcycle", Rate = "20.00 TK" },
                new TollRateItem { VehicleType = "Car / Jeep", Rate = "100.00 TK" },
                new TollRateItem { VehicleType = "Bus (Big)", Rate = "350.00 TK" },
                new TollRateItem { VehicleType = "Truck", Rate = "400.00 TK" }
            };
        }
    }
}
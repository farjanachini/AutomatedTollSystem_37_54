using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages
{
    public class Vehicle_DetailsModel : PageModel
    {
        private readonly ApplicationDbContext db;

       
        public Vehicle_DetailsModel(ApplicationDbContext db)
        {
            this.db = db;
        }

        public Vehicle Vehicle { get; set; }

       
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Vehicle = await db.Vehicles.FirstOrDefaultAsync(a => a.Id == id);

            if (Vehicle == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
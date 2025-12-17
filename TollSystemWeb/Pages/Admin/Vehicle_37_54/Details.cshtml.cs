using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages.Admin.Vehicle_37_54
{
    public class DetailsModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public DetailsModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Vehicle Vehicle { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(m => m.Id == id);

            if (vehicle is not null)
            {
                Vehicle = vehicle;

                return Page();
            }

            return NotFound();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages.Admin.Transaction_37_54
{
    public class DetailsModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public DetailsModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Transaction Transaction { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FirstOrDefaultAsync(m => m.Id == id);

            if (transaction is not null)
            {
                Transaction = transaction;

                return Page();
            }

            return NotFound();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages.Admin.Violation_37_54
{
    public class CreateModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public CreateModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Violation Violation { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Violations.Add(Violation);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

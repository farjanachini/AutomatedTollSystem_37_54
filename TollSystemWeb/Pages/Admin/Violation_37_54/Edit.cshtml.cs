using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages.Admin.Violation_37_54
{
    public class EditModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public EditModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Violation Violation { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var violation =  await _context.Violations.FirstOrDefaultAsync(m => m.Id == id);
            if (violation == null)
            {
                return NotFound();
            }
            Violation = violation;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Violation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ViolationExists(Violation.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ViolationExists(int id)
        {
            return _context.Violations.Any(e => e.Id == id);
        }
    }
}

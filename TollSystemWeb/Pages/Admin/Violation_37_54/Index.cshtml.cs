using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages.Admin.Violation_37_54
{
    public class IndexModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public IndexModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Violation> Violation { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Violation = await _context.Violations.ToListAsync();
        }
    }
}

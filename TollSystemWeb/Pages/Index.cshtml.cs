using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Models;

namespace TollSystemWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly TollSystemWeb.Data.ApplicationDbContext _context;

        public IndexModel(TollSystemWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Vehicle> Vehicles { get; set; } = default!;
        public IList<User> Users { get; set; } = default!;

        // নতুন যোগ করা প্রপার্টিজ
        public IList<Transaction> Transactions { get; set; } = default!;
        public IList<Violation> Violations { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // ১. শুধু HomePage-এ দেখানোর জন্য সিলেক্টেড গাড়িগুলো লোড করা হচ্ছে
            Vehicles = await _context.Vehicles
                .Where(v => v.DisplayOnHomePage)
                .ToListAsync();

            // ২. সব ইউজারদের লোড করা হচ্ছে
            Users = await _context.Users.ToListAsync();

            // ৩. সব ট্রানজাকশন লোড করা হচ্ছে (সবচেয়ে নতুনগুলো আগে দেখানোর জন্য OrderByDescending ব্যবহার করা হয়েছে)
            Transactions = await _context.Transactions
                .OrderByDescending(t => t.TransactionDate)
                .Take(10) // আপাতত ১০টি দেখাবে
                .ToListAsync();

            // ৪. সব ভায়োলেশন বা জরিমানাগুলো লোড করা হচ্ছে
            Violations = await _context.Violations
                .OrderByDescending(v => v.IncidentDate)
                .ToListAsync();
        }
    }
}
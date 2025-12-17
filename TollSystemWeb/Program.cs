using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TollSystemWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// --- নিচের এই অংশে Admin ফোল্ডার লক করার কোড যোগ করা হয়েছে ---
builder.Services.AddRazorPages(options =>
{
    // এটি নিশ্চিত করবে যে Admin ফোল্ডারের ভেতরের সব পেজে যেতে হলে লগইন করতে হবে
    options.Conventions.AuthorizeFolder("/Admin");
});
// -------------------------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles(); // এটি নিশ্চিত করুন

app.UseRouting();

// Authentication অবশ্যই Authorization এর আগে থাকতে হবে
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
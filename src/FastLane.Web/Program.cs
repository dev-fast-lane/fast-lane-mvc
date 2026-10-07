using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FastLane.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Services: SQLite database, Identity (users + roles), MVC and the question seeder
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Login/registration pages come from the Identity UI; users are stored in the same database
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<QuestionSeeder>();
builder.Services.AddScoped<MoneyService>();

var app = builder.Build();

// Create/update the database and add the seed questions that are missing
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<QuestionSeeder>().SeedAsync();
}

// Request pipeline: error handling first, then routing, auth and endpoints
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Show our own error page for 404 and other error status codes
app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// URLs map to controller/action/id, e.g. /Game/Building/school_frontend
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Razor Pages are only used by the Identity UI (/Identity/Account/...)
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

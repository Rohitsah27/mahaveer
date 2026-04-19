using dotnet_smrs_web_app.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================
// SERVICES
// =====================
builder.Services
    .AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// ✅ ADD SESSION SERVICES
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MyCon"))
);

var app = builder.Build();

// =====================
// MIDDLEWARE
// =====================

// app.UsePathBase("/crm");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ SESSION MUST BE AFTER ROUTING
app.UseSession();

app.UseAuthorization();

// =====================
// ROUTING
// =====================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
using Microsoft.EntityFrameworkCore;
using StudentManagement2.Data;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);

//DB context
builder.Services.AddDbContext<ApplicationContext>(context =>
context.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

//Controllers+views
builder.Services.AddControllersWithViews();

var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.UseStaticFiles();
app.UseRouting();

//app.UseAuthorization();

// ROUTE SETUP
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
app.Run();

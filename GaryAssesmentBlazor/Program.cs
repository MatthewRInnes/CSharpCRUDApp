using Microsoft.EntityFrameworkCore;
using GaryAssesmentBlazor.Data;

var builder = WebApplication.CreateBuilder(args);

// Here we read the connection string from appsettings.json.
// This tells the app how to connect to the SQL Server database.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// This line registers our ApplicationDbContext so we can use it in the app.
// We tell it to use SQL Server with the connection string above.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// This line makes sure Razor Pages are available in the application.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

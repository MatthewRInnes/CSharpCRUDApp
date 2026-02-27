using Microsoft.EntityFrameworkCore;
using GaryAssesmentBlazor.Models;

namespace GaryAssesmentBlazor.Data
{
    // This class is the main link between our C# code and the database.
    // It tells Entity Framework Core which tables we want and how to connect.
    public class ApplicationDbContext : DbContext
    {
        // The options here (like the connection string) are passed in from Program.cs.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This DbSet represents the Products table in the database.
        // Each Product object in C# becomes a row in this table.
        public DbSet<Product> Products { get; set; }
    }
}


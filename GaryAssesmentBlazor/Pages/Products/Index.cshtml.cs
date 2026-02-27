using System.Collections.Generic;
using System.Threading.Tasks;
using GaryAssesmentBlazor.Data;
using GaryAssesmentBlazor.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GaryAssesmentBlazor.Pages.Products
{
    // This page model handles the logic for listing all products.
    public class IndexModel : PageModel
    {
        // This is our link to the database.
        private readonly ApplicationDbContext _context;

        // We inject the database context through the constructor so we can use it below.
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This list will hold all products and is used by the Razor page to show them.
        public IList<Product> Products { get; set; } = new List<Product>();

        // This method runs when the page is first loaded (HTTP GET).
        public async Task OnGetAsync()
        {
            // Here we fetch all products from the database and store them in the list.
            Products = await _context.Products.ToListAsync();
        }
    }
}


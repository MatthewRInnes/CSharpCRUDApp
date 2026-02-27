using System.Threading.Tasks;
using GaryAssesmentBlazor.Data;
using GaryAssesmentBlazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GaryAssesmentBlazor.Pages.Products
{
    // This page only needs to show one product, no editing here.
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Again we bring in the database context using the constructor.
        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This property holds the product we want to look at.
        public Product? Product { get; set; }

        // This runs when the page is opened. We expect an id in the URL.
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            // If no id is given we just show not found.
            if (id == null)
            {
                return NotFound();
            }

            // Find the product in the database with the same id.
            Product = await _context.Products.FindAsync(id);

            // If there is no product, again we say not found.
            if (Product == null)
            {
                return NotFound();
            }

            // If we get here we have a product and can show the page.
            return Page();
        }
    }
}


using System.Threading.Tasks;
using GaryAssesmentBlazor.Data;
using GaryAssesmentBlazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GaryAssesmentBlazor.Pages.Products
{
    // This page handles the two steps of deleting:
    // 1. Show the product and ask if the user is sure.
    // 2. If they say yes, remove it from the database.
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This holds the product we might delete.
        [BindProperty]
        public Product? Product { get; set; }

        // GET: load the product to check before deleting.
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Product = await _context.Products.FindAsync(id);

            if (Product == null)
            {
                return NotFound();
            }

            // Show the page so the user can decide.
            return Page();
        }

        // POST: user confirmed delete, so we remove it.
        public async Task<IActionResult> OnPostAsync()
        {
            if (Product == null)
            {
                // Just in case something weird happens.
                return NotFound();
            }

            var productFromDb = await _context.Products.FindAsync(Product.Id);
            if (productFromDb == null)
            {
                return NotFound();
            }

            // Remove product and save the changes.
            _context.Products.Remove(productFromDb);
            await _context.SaveChangesAsync();

            // Small message so the user sees it worked.
            TempData["SuccessMessage"] = "Product deleted succesfully.";

            // Go back to the list.
            return RedirectToPage("Index");
        }
    }
}


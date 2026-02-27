using System.Threading.Tasks;
using GaryAssesmentBlazor.Data;
using GaryAssesmentBlazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GaryAssesmentBlazor.Pages.Products
{
    // This page model looks after loading and saving a product that we want to edit.
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // We pass the database context in so we can reuse it.
        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This holds the product we are editing. The form will fill this in.
        [BindProperty]
        public Product Product { get; set; }

        // This runs when we open the page (GET) and needs the id of the product.
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            // If id is missing, we just say the page was not found.
            if (id == null)
            {
                return NotFound();
            }

            // Here we try to load the product from the database.
            Product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            // If we did not find a product, we also return not found.
            if (Product == null)
            {
                return NotFound();
            }

            // If all is good, show the page with the product data filled in.
            return Page();
        }

        // This runs when we press the save button (POST).
        public async Task<IActionResult> OnPostAsync()
        {
            // If the form is not valid, show the page again with error messages.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // We tell EF Core that this product has been changed.
            _context.Attach(Product).State = EntityState.Modified;

            try
            {
                // Try to save the changes to the database.
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If something goes wrong, check if the product still exists.
                if (!_context.Products.Any(p => p.Id == Product.Id))
                {
                    return NotFound();
                }
                else
                {
                    // This is a simple student project so we just throw the error again.
                    throw;
                }
            }

            // Show a simple success message next time we see the list page.
            TempData["SuccessMessage"] = "Product updated ok.";

            // Go back to the list of products.
            return RedirectToPage("Index");
        }
    }
}


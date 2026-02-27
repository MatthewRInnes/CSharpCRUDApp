using System.Threading.Tasks;
using GaryAssesmentBlazor.Data;
using GaryAssesmentBlazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GaryAssesmentBlazor.Pages.Products
{
    // This page model handles the logic for creating a new product.
    public class CreateModel : PageModel
    {
        // This lets us talk to the database.
        private readonly ApplicationDbContext _context;

        // The context is passed in so we can use it in our methods.
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // This property holds the product the user is creating.
        // The BindProperty attribute lets the form values fill this object automatically.
        [BindProperty]
        public Product Product { get; set; } = new Product();

        // This method runs when the page first loads (GET request).
        public void OnGet()
        {
            // We do not need to do anything special here for now.
        }

        // This method runs when the form is submitted (POST request).
        public async Task<IActionResult> OnPostAsync()
        {
            // This checks if the user filled in the form correctly (based on our validation rules).
            if (!ModelState.IsValid)
            {
                // If the form is not valid, we just show the page again with error messages.
                return Page();
            }

            // Here we add the new product to the database.
            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            // This message is shown on the list page after a successful save.
            TempData["SuccessMessage"] = "Product created successfully.";

            // After saving, we send the user back to the list of products.
            return RedirectToPage("Index");
        }
    }
}


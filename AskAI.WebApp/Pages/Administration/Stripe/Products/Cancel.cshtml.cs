using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AskAI.WebApp.Pages.Administration.Stripe.Products
{
    public class CancelModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            Console.WriteLine("Stripe Checkout Cancelled. Return the user to the Pricing page.");
            return RedirectToPage("/Pricing");
        }
    }
}

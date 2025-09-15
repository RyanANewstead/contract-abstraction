using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.AI
{
    public class UIModel : PageModel
    {
        private readonly OrganisationService _organisationService;
        public UIModel(OrganisationService organisationService)
        {
            _organisationService = organisationService;
        }
        [BindProperty]
        public Organisation Organisation { get; set; }
        [BindProperty(SupportsGet = true)]
        public Guid? Id { get; set; }
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if(id==null)
            {
                return Unauthorized();
            }
            Organisation = _organisationService.GetOrganisation(Guid.Parse(id));
            return Page();
        }
    }
}

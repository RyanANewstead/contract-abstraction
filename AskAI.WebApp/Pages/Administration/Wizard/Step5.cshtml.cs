using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Administration.Wizard
{
    [Authorize]
    public class Step5Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;

        public Step5Model(SettingService settingService, UserService userService, OrganisationService organisationService)
        {
            _settingService = settingService;
            _userService = userService;
            _organisationService = organisationService;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            if (!thisUser.IsOrgAdmin)
            {
                return RedirectToPage("/Dashboard");
            }

            //mark the assistant as complete
            Organisation organisation = thisUser.Organisation;
            organisation.WizardCancelled=true;
            _organisationService.UpdateOrganisations(organisation, thisUser.Email);
           
            return Page();
        }
        
    }
}
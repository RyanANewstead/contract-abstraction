using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Administration.Wizard
{
    [Authorize]
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class Step1Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        [BindProperty]
        public string AssistantName { get; set; }
        [BindProperty]
        public string LandingPageUrlTag { get; set; }
        [BindProperty]
        public string OrganisationName{get;set;}
        public Step1Model(SettingService settingService, UserService userService, OrganisationService organisationService)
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

            OrganisationName = thisUser.Organisation.OrganisationName;

            if(thisUser.Organisation.AssistantName!=null)
            {
                AssistantName = thisUser.Organisation.AssistantName;
            }
            else
            {
                AssistantName = "Ask COMPANY";
            }

            LandingPageUrlTag = thisUser.Organisation.LandingPageUrlTag;
            if(string.IsNullOrEmpty(LandingPageUrlTag))
            {
                LandingPageUrlTag = OrganisationName.Replace(" ", "-");
            }

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {

            var action = Request.Form["action"];
            if (action == "cancelwizard")
            {
                User user = _userService.GetUserByAuthId(User.Identity.Name);
                Organisation org = user.Organisation;
                org.WizardCancelled=true;
                _organisationService.UpdateOrganisations(org, user.Email);
                return RedirectToPage("/Dashboard");
            }
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            Organisation organisation = thisUser.Organisation;
            organisation.OrganisationName=OrganisationName;
            organisation.AssistantName=AssistantName;
            organisation.LandingPageUrlTag=LandingPageUrlTag;
            _organisationService.UpdateOrganisations(organisation, thisUser.Email);
            return RedirectToPage("Step2");
        }
        public async Task<IActionResult> OnPostCheckTagInUseAsync(string tag)
        {
            var user = _userService.GetUserByAuthId(User.Identity.Name);
            var isInUse = _organisationService.CheckTagInUse(tag,user.Organisation.Id);
           
            return new JsonResult(isInUse);
        }
    }
}
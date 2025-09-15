using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using Newtonsoft.Json;
using System.Text;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace AskAI.WebApp.Pages.Administration.Wizard
{
    [Authorize]
    public class Step3Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        public string AssistantName { get; set; }
        [BindProperty]
        public string AssistantInstructions { get; set; }
        
        public Step3Model(SettingService settingService, UserService userService, OrganisationService organisationService)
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

            AssistantInstructions = thisUser.Organisation.AIInstructions;

            //Make a request to OpenAI to create the markdown instructions of the assistant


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
            
            //create a client to call https://api.openai.com/v1/chat/completions. We will add Content-Type and Authorization headers
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            Organisation organisation = thisUser.Organisation;
            organisation.AIInstructions = AssistantInstructions;
            _organisationService.UpdateOrganisations(organisation, thisUser.Email);



            return RedirectToPage("Step4");
        }
    }
}
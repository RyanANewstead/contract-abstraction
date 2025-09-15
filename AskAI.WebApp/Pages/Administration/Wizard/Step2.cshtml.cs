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
    public class Step2Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        public string AssistantName { get; set; }
        [BindProperty]
        public string AssistantInstructions { get; set; }
        
        public Step2Model(SettingService settingService, UserService userService, OrganisationService organisationService)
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

            AssistantName = thisUser.Organisation.AssistantName;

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
            var settings = _settingService.GetSettings();

            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);

            var client = new RestClient("https://api.openai.com/v1/chat/completions");
            RestRequest apirequest= new RestRequest("", Method.Post);
                
            apirequest.AddHeader("Authorization", "Bearer " + Encryption.Decrypt(settings.OpenAIKey));
            apirequest.AddHeader("Content-Type", "application/json");
            apirequest.AddJsonBody(new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are a helpful assistant available to create the most comprehensive markdown of AI Assistant Instructions. The user will provide the name of the assistant, the intent is for the creation of instructions to ensure the new assistant meets the objectives of the organisation, this includes ensuring policies and procedures passed into the assistant vector store are used as the source of knowledge, and public training knowledge is not to be used in references. All completions must only be in Markdown format."
                    },
                    new
                    {
                        role = "user",
                        content = "Assistant Name will be " + thisUser.Organisation.AssistantName + ". Here are my additional instructions: " +  AssistantInstructions
                    }
                }
                

            });

            var assistantResponse = client.Execute(apirequest);
            var assistantResponseJson = JObject.Parse(assistantResponse.Content);
            
            var instructionMarkdown = assistantResponseJson["choices"][0]["message"]["content"].ToString();

            var organisation = thisUser.Organisation;
            organisation.AIInstructions = instructionMarkdown;
            _organisationService.UpdateOrganisations(organisation, thisUser.Email);

            return RedirectToPage("Step3");
        }
    }
}
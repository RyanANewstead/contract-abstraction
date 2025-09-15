using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using Newtonsoft.Json.Linq;
using RestSharp;
using Stripe.Tax;
using System.Reflection.Metadata;

namespace AskAI.WebApp.Pages.AI
{
    [Authorize]  
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class AssistantModel : PageModel
    {
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        private IWebHostEnvironment _env;
        private readonly SettingService _settingService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AssistantModel(OrganisationService organisationService, UserService userService, IWebHostEnvironment env, SettingService settingService, IHttpContextAccessor httpContextAccessor)
        {
            _organisationService = organisationService;
            _userService = userService;
            _env = env;
            _settingService = settingService;
            _httpContextAccessor = httpContextAccessor;
        }
        [BindProperty]
        public Organisation Organisation { get; set; }
        [BindProperty]
        public string PublicWebsite { get; set; }
        [BindProperty]
        public string LandingPageUrl { get; set; }
        [BindProperty]
        public string FrameInitialPrompt { get; set; }
        [BindProperty]
        public bool FrameShowAssistantOnLoad { get; set; }
        [BindProperty]
        public bool FrameMaximizeAssistantOnLoad { get; set; }
        public void OnGet()
        {
            var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            Organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id, thisUser.Email);
            Organisation.AIAssistantId = string.IsNullOrEmpty(Organisation.AIAssistantId) ? "" : Encryption.Decrypt(Organisation.AIAssistantId);

            FrameInitialPrompt = Organisation.IFrameInitialPrompt;
            FrameShowAssistantOnLoad = Organisation.IFrameShowAssistantOnLoad;
            FrameMaximizeAssistantOnLoad = Organisation.IFrameMaximizeAssistantOnLoad;

            var request = _httpContextAccessor.HttpContext.Request;
            string host = request.Host.Host;
            string port = request.Host.Port.HasValue ? ":" + request.Host.Port : "";
            PublicWebsite = request.Scheme + "://" + host + port;
            LandingPageUrl = PublicWebsite + "/Customer/" + Organisation.LandingPageUrlTag;
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            var organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id);
            
            Setting settings = _settingService.GetSettings();
            OpenAIService openAIService = new OpenAIService(_organisationService);

            var action = Request.Form["action"];
            if (action == "delete")
            {

                openAIService.DeleteAssistant(organisation, Encryption.Decrypt(settings.OpenAIKey));

                organisation.AIAssistantId = "";
                organisation.AssistantName = "";
                organisation.AIInstructions = "";
                organisation.AIAssistantTargetWebsite = "";
                organisation.AIDocuments = null;
                organisation.VectorStoreId = null;
                organisation.AssistantTemperature=1;
                organisation.ShowAssistant = false;
                organisation.EnableLandingPage = false;
                organisation.EnableIFrame = false;
                _organisationService.UpdateOrganisations(organisation, User.Identity.Name);
                return RedirectToPage("/Dashboard");
            }
            if(action=="saveiframesettings")
            {
                
                organisation.IFrameInitialPrompt = FrameInitialPrompt;
                organisation.IFrameShowAssistantOnLoad = FrameShowAssistantOnLoad;
                organisation.IFrameMaximizeAssistantOnLoad = FrameMaximizeAssistantOnLoad;
                _organisationService.UpdateOrganisations(organisation, User.Identity.Name);
                return RedirectToPage("/AI/Assistant");
            }

            if(action=="wizard")
            {
                organisation.WizardCancelled = false;
                _organisationService.UpdateOrganisations(organisation, User.Identity.Name);
                return RedirectToPage("/Administration/Wizard/Step1");
            }

            organisation.AssistantName = Organisation.AssistantName;
            organisation.AIInstructions = Organisation.AIInstructions;
            organisation.AIAssistantTargetWebsite = Organisation.AIAssistantTargetWebsite;
            organisation.ShowAssistant = Organisation.ShowAssistant;
            organisation.AssistantTemperature = Organisation.AssistantTemperature;
            organisation.EnableLandingPage = Organisation.EnableLandingPage;
            organisation.EnableIFrame = Organisation.EnableIFrame;
            organisation.DisclaimerText=Organisation.DisclaimerText;

            //Upload files to OpenAI
            //get files in a List<string>
            List<string> fileIds = new List<string>();
            List<AIDocument> documents = organisation.AIDocuments;
            foreach (AIDocument document in documents)
            {
                if (!string.IsNullOrEmpty(document.FileId))
                {
                    fileIds.Add(document.FileId);
                }
            }

            var assistantId = string.IsNullOrEmpty(organisation.AIAssistantId)==true?null:Encryption.Decrypt(organisation.AIAssistantId).ToString();
            var vectorStoreId = string.IsNullOrEmpty(organisation.VectorStoreId) == true ? null : Encryption.Decrypt(organisation.VectorStoreId).ToString();

            var createdassistantId  = openAIService.CreateAssistant(assistantId, Encryption.Decrypt(settings.OpenAIKey),organisation.AssistantName,settings.GuardRailPrompt + " " + organisation.AIInstructions, fileIds, vectorStoreId,organisation.AssistantTemperature);
            if(createdassistantId!=""){
                organisation.AIAssistantId = Encryption.Encrypt(createdassistantId);
            }
            //create the js files
            AssistantService assistantService = new AssistantService();
            var request = _httpContextAccessor.HttpContext.Request;
            string host = request.Host.Host;
            string port = request.Host.Port.HasValue ? ":" + request.Host.Port : "";
            string PublicWebsite = request.Scheme + "://" + host + port;
            assistantService.CreateAssistantFiles(PublicWebsite, _env.WebRootPath, organisation.Id.ToString(), organisation.AssistantName, settings.ActiveItemBackgroundColor,organisation.DisclaimerText);

            assistantService.UpdateAssistantStyles(_env.WebRootPath, settings.ActiveItemBackgroundColor);

            _organisationService.UpdateOrganisations(organisation, User.Identity.Name);
            return RedirectToPage("/AI/Assistant");
        }
        public async Task<IActionResult> OnPostUploadAsync(string? id)
        {
            Setting settings = _settingService.GetSettings();
            var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            var organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id);

            var files = Request.Form.Files;
            foreach (var file in files)
            {
                if (file != null)
                {
                    // Get the file name with extension
                    var fileName = Path.GetFileName(file.FileName);

                    //remove special characters from fileName so it can be copied successfully
                    fileName = fileName.Replace("&", " ");
                    fileName = fileName.Replace("-", " ");
                    fileName = fileName.Replace("+", " ");
                    fileName = fileName.Replace("-", " ");

                    
                    //create the directory if it does not exist
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", organisation.Id.ToString());
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads",organisation.Id.ToString(), fileName);

                    //get web relative path
                    var relativePath = filePath.Replace(Directory.GetCurrentDirectory() + @"\wwwroot", "");




                    // Create a new file stream
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        // Copy the uploaded file to the new file stream
                        await file.CopyToAsync(fileStream);
                    }

                    //Upload file to OpenAI
                    string selectedFilePath = Path.Combine(_env.WebRootPath, "Uploads",organisation.Id.ToString(), fileName);

                    OpenAIService openAIService = new OpenAIService(_organisationService);
                    var uploadedFileId = openAIService.AddFile(selectedFilePath, Encryption.Decrypt(settings.OpenAIKey), organisation, User.Identity.Name);

                    DAL.Entities.AIDocument document = new DAL.Entities.AIDocument
                    {
                        DocumentName = fileName,
                        DocumentPath = relativePath,
                        FileId = uploadedFileId
                    };
                    _organisationService.UpsertFile(thisUser.Organisation.Id, document);
                }
            }
            return Page();
        }
        public async Task<IActionResult> OnPostRemoveAsync(string? id, string? fileName)
        {
            var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            AIDocument document = _organisationService.GetDocument(thisUser.Organisation.Id, fileName);

            _organisationService.RemoveFile(thisUser.Organisation.Id, document);

            Setting settings = _settingService.GetSettings();

            OpenAIService openAIService = new OpenAIService(_organisationService);
            openAIService.RemoveFile(document.FileId, Encryption.Decrypt(settings.OpenAIKey), Encryption.Decrypt(thisUser.Organisation.VectorStoreId));

            return Page();
        }
    }
}

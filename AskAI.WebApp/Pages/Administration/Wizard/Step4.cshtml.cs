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
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class Step4Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        private IWebHostEnvironment _env;

        
        [BindProperty]
        public Organisation Organisation { get; set; }
        
        public Step4Model(SettingService settingService, UserService userService, OrganisationService organisationService, IWebHostEnvironment env)
        {
            _settingService = settingService;
            _userService = userService;
            _organisationService = organisationService;
            _env = env;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            if (!thisUser.IsOrgAdmin)
            {
                return RedirectToPage("/Dashboard");
            }

            Organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id, thisUser.Email);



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
            return Page();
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
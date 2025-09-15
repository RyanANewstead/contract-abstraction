using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages
{
    
    public class IFrameModel : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IFrameModel(SettingService settingService, OrganisationService organisationService, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _settingService = settingService;
            _organisationService = organisationService;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }
        public Setting Setting { get; set; }
        [BindProperty]
        public Guid? Id { get; set; }
        public string PublicWebsite { get; set; }

        public Organisation Organisation { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            var skipSiteCheck = false;
            if(id!=null&&id!="Index"&& Guid.TryParse(id, out _))
            {
                Organisation = _organisationService.GetOrganisation(Guid.Parse(id));
                if(Organisation==null)
                {
                    return RedirectToPage("/Index");
                }
                if (!Organisation.EnableIFrame)
                {
                    return RedirectToPage("/Index");

                }
                Id=Guid.Parse(id);
                skipSiteCheck = true;
            }

            var request = _httpContextAccessor.HttpContext.Request;
            string host = request.Host.Host;
            string port = request.Host.Port.HasValue ? ":" + request.Host.Port : "";
            PublicWebsite = request.Scheme + "://" + host + port;

            Setting = _settingService.GetSettings();

            if (!skipSiteCheck)
            {
                if (Setting.UseFrontend == false)
                {
                    return RedirectToPage("/Dashboard");
                }
            }

            return Page();
        }
    }
}
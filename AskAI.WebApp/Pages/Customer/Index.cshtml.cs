using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Customer
{
    
    public class IndexModel : PageModel
    {
        
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;

        public IndexModel(SettingService settingService, OrganisationService organisationService)
        {
            _settingService = settingService;
            _organisationService = organisationService;
        }
        public Setting Setting { get; set; }
        [BindProperty]
        public Guid? Id { get; set; }
        [BindProperty]
        public Organisation Organisation { get; set; }
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            var skipSiteCheck = false;
            if(id!=null&&id!="Customer")
            {
                //if id is a guid then it is an organisation id, if it's not a guid then it's a landing page url tag
                Guid orgguid = Guid.Empty; //starts as empty and then we set it to the orgid based on the format of the id string
                if(Guid.TryParse(id,out Guid result))
                {
                    orgguid = result;
                }
                else
                {
                    var orgCheck = _organisationService.GetOrganisationByLandingPageUrlTag(id);
                    if(orgCheck!=null)
                    {
                        orgguid = orgCheck.Id;
                    }
                    else{
                        return RedirectToPage("/Index");
                    }
                }


                Organisation = _organisationService.GetOrganisation(orgguid);
                if(Organisation==null)
                {
                    return RedirectToPage("/Index");
                }
                if (!Organisation.EnableLandingPage)
                {
                    return RedirectToPage("/Index");

                }
                if(Organisation.EnableLandingPageSSO)
                {
                    //SSO for LandingPage is enabled, therefore check if user is authenticated, if not redirect to login page
                    //Check if LandingPageAuthenticated session variable is present
                    if(HttpContext.Session.GetString("LandingPageAuthenticated")==null)
                    {
                        return RedirectToPage("/SAML/LandingPage/Index", new { id = Organisation.Id.ToString() });
                    }
                }
                Id=orgguid;
                skipSiteCheck = true;
            }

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
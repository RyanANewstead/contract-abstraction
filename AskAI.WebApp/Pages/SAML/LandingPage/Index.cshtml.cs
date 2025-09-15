using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;
using Saml;
using System.Net;
using System.Security.Claims;

namespace AskAI.WebApp.Pages.SAML.LandingPage
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly OrganisationService _organisationService;
        private readonly SettingService _settingService;


        public IndexModel(OrganisationService organisationService,SettingService settingService,UserManager<IdentityUser> userManager,UserService userService,EmailService emailService,SignInManager<IdentityUser> signInManager,LoginHistoryService loginHistoryService)
        {
            _organisationService = organisationService;
            _settingService = settingService;
        }

        [BindProperty(SupportsGet = true)]
        public Guid? Id { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id,string? returnUrl = null)
        {
            if(id!=null)
            {
                Id = Guid.Parse(id);
                DAL.Entities.Organisation organisation = _organisationService.GetOrganisation(Guid.Parse(id));

                var samlEndpoint = organisation.LandingPageSSOLoginURL;

                string strReturnURL = returnUrl != null ? "?ReturnUrl=" + returnUrl : "";

                string url = Request.Scheme + "://" + Request.Host;
                string redir = url + "/SAML/LandingPage/" + organisation.Id.ToString();

            
                var request = new AuthRequest(
                    organisation.LandingPageSSOEntityID,
                    redir + strReturnURL
                    );

                return Redirect(request.GetRedirectUrl(samlEndpoint));
            }

            return Page();
        }

        public async Task<IActionResult> OnPost(string? returnUrl = null)
        {

            //Get the OrganisationId from the URL
            string orgId = Request.Path.Value.Split("/")[3];
            DAL.Entities.Organisation organisation = _organisationService.GetOrganisation(Guid.Parse(orgId));

            Setting settings = _settingService.GetSettings();
            string samlCertificate = organisation.LandingPageSSOSigningCertificate;
            var samlResponse = new Response(samlCertificate, Request.Form["SAMLResponse"]);
            if (samlResponse.IsValid())
            {
                //Set a session value to indicate that the user is authenticated
                HttpContext.Session.SetString("LandingPageAuthenticated", "true");
                return RedirectToPage("/Customer/Index",new {id=organisation.LandingPageUrlTag});
                
            }
            ModelState.AddModelError("", "An error occurred during SAML handshake or authorization");
            return Page();
        }
    }
}

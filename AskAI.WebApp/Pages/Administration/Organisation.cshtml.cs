using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace AskAI.WebApp.Pages.Administration
{
    [Authorize]
    [IgnoreAntiforgeryToken(Order = 1001)]


    public class OrganisationModel : PageModel
    {
        private readonly UserService _userService;
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly StripeProductService _stripeProductService;
        public OrganisationModel(UserService userService, OrganisationService organisationService,SettingService settingService,StripeProductService stripeProductService)
        {
            _userService = userService;
            _organisationService = organisationService;
            _settingService=settingService;
            _stripeProductService=stripeProductService;
        }
        [BindProperty]
        public Organisation Organisation { get; set; }
        public List<User> Users { get; set; }
        public bool OrganisationSSOEnabled { get; set; }
        public string ReplyUrl { get; set; }    
        public string LandingPageReplyUrl{ get; set; }
        public bool EnableStripeForOrgs { get; set; }
        public string SelectedPlan { get;set; }
        [BindProperty]
        public string LandingPageUrlTag{get;set;}
        public async Task<IActionResult> OnGetAsync()
        {
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            Setting setting = _settingService.GetSettings();
            if (!thisUser.IsOrgAdmin||!setting.UseOrganisations)
            {
                return RedirectToPage("../Dashboard");
            }
            
            Organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id,thisUser.Email);
            Users = _userService.GetUsersForOrganisation(thisUser.Organisation.Id.ToString());
            OrganisationSSOEnabled = setting.EnableOrganisationSSO;
            EnableStripeForOrgs = setting.OrganisationsRequireSubscription;

            LandingPageUrlTag=Organisation.LandingPageUrlTag;
            if (string.IsNullOrEmpty(Organisation.LandingPageUrlTag))
            {
                string landingPageUrlTag = Organisation.OrganisationName.Replace(" ", "-");
                landingPageUrlTag = Regex.Replace(landingPageUrlTag, "[^a-zA-Z0-9-]", "");
                LandingPageUrlTag = landingPageUrlTag;
            }
            
            
            if(Organisation.SubscriptionPlan!=null)
            {
                
                var stripeProduct=_stripeProductService.GetStripeProduct(Guid.Parse(Organisation.SubscriptionPlan), thisUser.Email);   
                SelectedPlan= stripeProduct.Name + " ($" + stripeProduct.Amount.ToString("N2") + "/" + stripeProduct.Frequency + ")";
            }

            //get the current website url excluding the page
            string url = Request.Scheme + "://" + Request.Host;
            //build the URL so it's in a format of https://localhost:44300/SAML/12345678-1234-1234-1234-123456789012
            
            ReplyUrl = url + "/SAML/" + Organisation.Id.ToString();
            LandingPageReplyUrl = url + "/SAML/LandingPage/" + Organisation.Id.ToString();


            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Organisation.AIDocuments");

            var action = Request.Form["action"];
            if (action == "updatetag")
            {
                var usertag = _userService.GetUserByAuthId(User.Identity.Name);
                var organisationTag = _organisationService.GetOrganisation(usertag.Organisation.Id);
                organisationTag.LandingPageUrlTag = LandingPageUrlTag;
                _organisationService.UpdateOrganisations(organisationTag,usertag.Email);
                return RedirectToPage("../Administration/Organisation");
            }

            if(ModelState.IsValid)
            {

                var organisation = _organisationService.GetOrganisation(Organisation.Id);
                organisation.OrganisationName=Organisation.OrganisationName;
                organisation.ABN= Organisation.ABN;
                organisation.EnforceMFA= Organisation.EnforceMFA;
                organisation.EnableSSO=Organisation.EnableSSO;
                organisation.EnableAutoSSORegistration=Organisation.EnableAutoSSORegistration;
                organisation.SkipEmailVerification=Organisation.SkipEmailVerification;
                organisation.EmailDomainMask=Organisation.EmailDomainMask;
                organisation.EntityID=Organisation.EntityID;
                organisation.LoginURL=Organisation.LoginURL;
                organisation.SigningCertificate=Organisation.SigningCertificate;
                organisation.EnableLandingPageSSO=Organisation.EnableLandingPageSSO;
                organisation.LandingPageSSOEntityID=Organisation.LandingPageSSOEntityID;
                organisation.LandingPageSSOLoginURL=Organisation.LandingPageSSOLoginURL;
                organisation.LandingPageSSOSigningCertificate=Organisation.LandingPageSSOSigningCertificate;
                organisation.RCAPI=Organisation.RCAPI;
                organisation.RCAPIClientId=Organisation.RCAPIClientId;
                organisation.RCAPISecret=Organisation.RCAPISecret;

                _organisationService.UpdateOrganisations(organisation,User.Identity.Name);
                return RedirectToPage("../Dashboard");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostCheckTagInUseAsync(string tag)
        {
            var user = _userService.GetUserByAuthId(User.Identity.Name);
            var isInUse = _organisationService.CheckTagInUse(tag,user.Organisation.Id);
           
            return new JsonResult(isInUse);
        }
    }
}

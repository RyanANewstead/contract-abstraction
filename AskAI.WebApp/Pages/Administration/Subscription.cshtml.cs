using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;
using StripeAlias = Stripe; // Define an alias for the Stripe namespace


namespace AskAI.WebApp.Pages.Administration
{
    [Authorize]
    public class SubscriptionModel : PageModel
    {
        private readonly OrganisationService _organisationService;
        private readonly SettingService _settingService;
        private readonly UserService _userService;
        private readonly StripeProductService _stripeProductService;

        public SubscriptionModel(OrganisationService organisationService, SettingService settingService, UserService userService, StripeProductService stripeProductService)
        {
            _organisationService = organisationService;
            _settingService = settingService;
            _userService = userService;
            _stripeProductService = stripeProductService;
        }

        [BindProperty]
        public StripeAlias.Subscription MyStripeSubscription { get; set; }
        [BindProperty]
        public StripeAlias.Customer MyStripeCustomer { get; set; }
        [BindProperty]
        public string Created { get; set; }
        [BindProperty]
        public string CurrentPeriodEnd { get; set; }
        [BindProperty]
        public string Price { get; set; }
        [BindProperty]
        public StripeProduct StripeProduct { get; set; }
        [BindProperty]
        public string StripeCustomerPortalUrl { get; set; }
        public Setting Setting { get; set; }
        public List<User> OrgAdmins { get; set; }
        [BindProperty]
        public string UpdateBillerName { get; set; }
        [BindProperty]
        public string UpdateBillerEmail { get; set; }
        

        public async Task<IActionResult> OnGetAsync()
        {
            var ThisUser = _userService.GetUserByAuthId(User.Identity.Name);
            if(ThisUser.IsOrgAdmin!=true)
            {
                return RedirectToPage("/Dasboard");
            }

            Setting=_settingService.GetSettings();

            Organisation organisation = _organisationService.GetOrganisation(ThisUser.Organisation.Id);

            OrgAdmins = _userService.GetUsersForOrganisation(organisation.Id.ToString());

            if(string.IsNullOrEmpty(organisation.StripeSubscriptionId))
            {
                return RedirectToPage("/Administration/Organisation"); 
            }

            var stripeProduct = _stripeProductService.GetStripeProduct(Guid.Parse(organisation.SubscriptionPlan),User.Identity.Name);

            StripeCustomerPortalUrl=Setting.StripeCustomerPortalUrl;

            if (organisation.StripeSubscriptionId != null)
            {
                StripeProduct=stripeProduct;
                StripeAlias.StripeConfiguration.ApiKey = Encryption.Decrypt(Setting.StripeSecretKey);
                var service = new StripeAlias.SubscriptionService();
                MyStripeSubscription = service.Get(Encryption.Decrypt(organisation.StripeSubscriptionId));
                
                var customerService = new StripeAlias.CustomerService();
                MyStripeCustomer = customerService.Get(organisation.StripeCustomerId);

                Created = new MyTime(_userService).ConvertUTCToLocalTime(MyStripeSubscription.Created, ThisUser.TimeZone).ToString("dd/MM/yyyy hh:mm:ss tt");
                CurrentPeriodEnd = new MyTime(_userService).ConvertUTCToLocalTime(MyStripeSubscription.CurrentPeriodEnd, ThisUser.TimeZone).ToString("dd/MM/yyyy hh:mm:ss tt");
                Price = "$" + (Convert.ToDecimal(MyStripeSubscription.Items.Data[0].Price.UnitAmount) / 100).ToString("N2");
                return Page();
            }
            else
            {
                // Response.Redirect("/Administration/Stripe/Products/Plans");
                return RedirectToPage("/Dashboard");
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var action = Request.Form["action"];

            if (string.Equals(action, "changebiller", StringComparison.OrdinalIgnoreCase))
            {
                var user = _userService.GetUserByAuthId(User.Identity.Name);
                var settings = _settingService.GetSettings();
                StripeAlias.StripeConfiguration.ApiKey = Encryption.Decrypt(settings.StripeSecretKey);
                var customerService = new StripeAlias.CustomerService();
                var updateOptions = new StripeAlias.CustomerUpdateOptions
                {
                    Name = UpdateBillerName,
                    Email = UpdateBillerEmail
                };
                customerService.Update(user.Organisation.StripeCustomerId, updateOptions);

            }
            return RedirectToPage("/Administration/Subscription");
        }
    }
}

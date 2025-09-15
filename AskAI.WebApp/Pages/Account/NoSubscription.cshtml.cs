using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AskAI.WebApp.Pages.Account
{
   
    public class NoSubscription : PageModel
    {
        private readonly UserService _userService;
        private readonly SettingService _settingService;
        [BindProperty]
        public User UserModel { get; set; }
        public NoSubscription(UserService userService, SettingService settingService)
        {
            _userService = userService;
            _settingService = settingService;
        }
         [BindProperty]
        public string StripeCustomerPortalUrl { get; set; }
        public void OnGet()
        {
            UserModel = _userService.GetUserByAuthId(User.Identity.Name);
            Setting setting = _settingService.GetSettings();
            StripeCustomerPortalUrl = setting.StripeCustomerPortalUrl;
        }

    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages
{
    
    public class IndexModel : PageModel
    {
        
        private readonly SettingService _settingService;
        

        public IndexModel(SettingService settingService)
        {
            _settingService = settingService;
           
        }
        public Setting Setting { get; set; }
        
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            
            Setting = _settingService.GetSettings();

            
            if (Setting.UseFrontend == false)
            {
                return RedirectToPage("/Dashboard");
            }

            if(!string.IsNullOrEmpty(Setting.FrontEndRedirectUrl) && Setting.FrontEndRedirectUrl != "/Index")
            {
                return Redirect(Setting.FrontEndRedirectUrl);
            }            

            return Page();
        }
    }
}
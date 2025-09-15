using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using AskAI.DAL.Models;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace AskAI.WebApp.Pages.Contracts.Loader
{
    [Authorize]
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class Step5Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        [BindProperty]
        public List<DAL.Entities.Contract> Contracts { get; set; }
        [BindProperty]
        public NewStatus SelectedContract { get; set; }
        
        public Step5Model(SettingService settingService, UserService userService, OrganisationService organisationService)
        {
            _settingService = settingService;
            _userService = userService;
            _organisationService = organisationService;
        }
        public async Task<IActionResult> OnGetAsync(string? id)
        {
            return Page();
        }
    }
}
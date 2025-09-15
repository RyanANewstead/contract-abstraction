using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Administration
{
    public class NotificationTemplatesModel : PageModel
    {
        private readonly UserService _userService;
        private readonly NotificationTemplateService _notificationTemplateService;

        public NotificationTemplatesModel(UserService userService, NotificationTemplateService notificationTemplateService)
        {
            _userService = userService;
            _notificationTemplateService = notificationTemplateService;
        }

        public List<DAL.Entities.NotificationTemplate> NotificationTemplates { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            User user = _userService.GetUserByAuthId(User.Identity.Name);

            if(!user.IsAdmin)
            {
                return RedirectToPage("../Dashboard");
            }

            NotificationTemplates = _notificationTemplateService.GetAll();

            return Page();
        }
    }
}

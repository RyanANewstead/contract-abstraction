using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Administration
{
    public class NotificationTemplateJsonModel : PageModel
    {
        private readonly NotificationTemplateService _notificationTemplateService;

        public NotificationTemplateJsonModel(NotificationTemplateService notificationTemplateService)
        {
            _notificationTemplateService = notificationTemplateService;
        }

        public async Task<ActionResult> OnGetAsync(string? id)
        {
            if(id!=null)
            {
                NotificationTemplate notificationTemplate = _notificationTemplateService.GetById(Guid.Parse(id));
                return new JsonResult(notificationTemplate.TemplateJson);
            }
            return Page();
        }
    }
}

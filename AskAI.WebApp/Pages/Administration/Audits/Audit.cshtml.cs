using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Administration.Audits
{
    [Authorize]
    public class AuditModel : PageModel
    {
        private readonly AuditService _auditService;
        private readonly UserService _userService;
        public AuditModel(AuditService auditService, UserService userService)
        {
            _auditService = auditService;
            _userService = userService;
        }
        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }
        public Audit Audit { get; set; }
        public void OnGet(string? id)
        {
            User user = _userService.GetUserByAuthId(User.Identity.Name);
            if (!user.IsAdmin && !user.IsOrgAdmin)
            {
                RedirectToPage("/Dashboard");
            }
            if (id != null)
            {
                //edit mode
                Audit = _auditService.GetAudit(Guid.Parse(id));
				Audit.Date = new MyTime(_userService).ConvertUTCToLocalTimeForUser(true, Audit.Date, User.Identity.Name);

			}
		}
    }
}

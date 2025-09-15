using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Account
{
    public class LoginRemoteDeviceModel : PageModel
    {
        private readonly DeviceLoginRequestService _deviceLoginRequestService;
        public LoginRemoteDeviceModel(DeviceLoginRequestService deviceLoginRequestService)
        {
            _deviceLoginRequestService = deviceLoginRequestService;
        }
        [BindProperty]
        public string LoginCode { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            var deviceLoginRequest = _deviceLoginRequestService.GetDeviceLoginRequest(LoginCode);
            if (deviceLoginRequest != null)
            {
                var random = new Random();
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                var result = new string(Enumerable.Repeat(chars, 18)
                  .Select(s => s[random.Next(s.Length)]).ToArray());


                deviceLoginRequest.AuthenticationCode = result;
                deviceLoginRequest.UserEmail = User.Identity.Name;
                _deviceLoginRequestService.UpdateDeviceLoginRequest(deviceLoginRequest);
                return RedirectToPage("Profile");
            }
            ModelState.AddModelError("LoginCode", "Invalid Login Code");
            return Page();
        }
        
    }
}

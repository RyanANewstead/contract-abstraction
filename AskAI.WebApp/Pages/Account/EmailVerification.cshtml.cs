using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Account
{
   
    public class EmailVerificationModel : PageModel
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserService _userService;
        private readonly LoginHistoryService _loginHistoryService;
        
        
        private readonly EmailService _emailService;
        public EmailVerificationModel(UserManager<IdentityUser> userManager,SignInManager<IdentityUser> signInManager,UserService userService,LoginHistoryService loginHistoryService)
        {
            _userManager=userManager;
            _signInManager=signInManager;
            _userService=userService;
            _loginHistoryService=loginHistoryService;
            
        }
        public async Task<IActionResult> OnGetAsync(string? userId, string? code,string? Organisation,string? StripeProductId)
        {
            if(!string.IsNullOrEmpty(userId)&&!string.IsNullOrEmpty(code))
            {
                var user = await _userManager.FindByIdAsync(userId);

                if(user!=null)
                {
                    var result = await _userManager.ConfirmEmailAsync(user, code);
                    if (result.Succeeded)
                    {
                        if(!string.IsNullOrEmpty(StripeProductId))
                        {
                            //Sign in the user
                            await _signInManager.SignInAsync(user, false);

                            DAL.Entities.User logginInUser = new DAL.Entities.User();
                            logginInUser = _userService.GetUserByAuthId(user.Email);

                            //Log LoginHistory
                            _loginHistoryService.AddLoginHistory(new DAL.Entities.LoginHistory
                            {
                                Id = Guid.NewGuid(),
                                User = logginInUser,
                                Organisation = logginInUser.Organisation,
                                LoginTime = DateTime.UtcNow,
                            });
                            return RedirectToPage("/Pricing", new { StripeProductId = StripeProductId });
                        }

                        return RedirectToPage("../Dashboard");
                    }
                }
            }
            if(!string.IsNullOrEmpty(Organisation))
            {
                
            }
            return Page();
        }
    }

    
}
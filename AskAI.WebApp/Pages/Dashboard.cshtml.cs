using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using AskAI.DAL.Models;

namespace AskAI.WebApp.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly UserService _userService;
        private readonly OrganisationService _organisationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ContractService _contractService;
        public List<DAL.Entities.Contract> Contracts { get; set; }


        public DashboardModel( UserService userService, OrganisationService organisationService, IHttpContextAccessor httpContextAccessor, ContractService contractService)
        {
            _userService = userService;
            _organisationService = organisationService;
            _httpContextAccessor = httpContextAccessor;
            _contractService = contractService;
        }

        
        public async Task<IActionResult> OnGetAsync()
        {
            User user = _userService.GetUserByAuthId(User.Identity.Name);
            Organisation organisation = _organisationService.GetOrganisation(user.Organisation.Id);
            
            Contracts = _contractService.GetContracts(organisation.Id);

            return Page();
        }
        public DateTime LocalDate(DateTime utcDate)
		{

			return new MyTime(_userService).ConvertUTCToLocalTimeForUser(true, utcDate, User.Identity.Name);
		}
    }
}

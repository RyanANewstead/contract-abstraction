using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Contracts
{
    [Route("/Contracts")]
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly UserService _userService;
        private readonly ContractService _contractService;

        public IndexModel(ProductService productService, UserService userService, ContractService contractService)
        {
            _userService = userService;
            _contractService = contractService;
        }
        public List<DAL.Entities.Contract> Contracts { get; set; }
        public DateTime LocalDate(DateTime utcDate)
        {

            return new MyTime(_userService).ConvertUTCToLocalTimeForUser(true, utcDate, User.Identity.Name);
        }
        public void OnGet()
        {
            User user = _userService.GetUserByAuthId(User.Identity.Name);
            Contracts = _contractService.GetContracts(user.Organisation.Id).OrderBy(p => p.Title).ToList();
        }
    }
}

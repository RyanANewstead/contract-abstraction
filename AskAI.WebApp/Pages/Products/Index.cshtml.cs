using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;

namespace AskAI.WebApp.Pages.Product
{
    [Route("/Products")]
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly UserService _userService;
        public List<DAL.Entities.Product> Products { get; set; }
        public DateTime LocalDate(DateTime utcDate)
        {

            return new MyTime(_userService).ConvertUTCToLocalTimeForUser(true, utcDate, User.Identity.Name);
        }

        public IndexModel(ProductService productService, UserService userService)
        {
            _productService = productService;
            _userService = userService;
        }
        public void OnGet()
        {
            User user = _userService.GetUserByAuthId(User.Identity.Name);
            Products = _productService.GetProducts(user.Organisation.Id).OrderBy(p => p.ProductName).ToList();

        }
    }
}

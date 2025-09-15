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
    public class Step3Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        [BindProperty]
        public List<DAL.Entities.Contract> Contracts { get; set; }
        [BindProperty]
        public NewStatus SelectedContract { get; set; }
        
        public Step3Model(SettingService settingService, UserService userService, OrganisationService organisationService)
        {
            _settingService = settingService;
            _userService = userService;
            _organisationService = organisationService;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            if (!thisUser.IsOrgAdmin)
            {
                return RedirectToPage("/Dashboard");
            }

            
            var client = new RestClient(thisUser.Organisation.RCAPI);
            //use RestClient to connect to /api/token to get the token
            var tokenRequest = new RestRequest("/api/token", Method.Post);
            tokenRequest.AddJsonBody(new { 
                clientId = thisUser.Organisation.RCAPIClientId,
                secretKey = thisUser.Organisation.RCAPISecret
            });

            var tokenResponse = client.Execute(tokenRequest);
            var jsonResponse = JObject.Parse(tokenResponse.Content);
            string token = jsonResponse["token"].ToString();

            //use RestClient to connect to /api/contracts to get the contracts  
            var contractsRequest = new RestRequest("/api/contract", Method.Get);
            contractsRequest.AddHeader("Authorization", $"Bearer {token}");

            var contractsResponse = client.Execute(contractsRequest);
            if (contractsResponse.IsSuccessful)
            {
                var contractsJson = JArray.Parse(contractsResponse.Content);

                var contracts = new List<DAL.Entities.Contract>();
                
                foreach (var contractJson in contractsJson)
                {
                    var contract = new DAL.Entities.Contract();
                    
                    contract.ContractID = int.Parse(contractJson["contractId"].ToString());
                    contract.ContractNumber = contractJson["contractNumber"].ToString();
                    contract.ContractDesc = contractJson["title"].ToString();
                    contract.SupplierID = int.Parse(contractJson["supplierId"].ToString());
                    // Map other properties as needed
                    
                    contracts.Add(contract);
                }

                Contracts = contracts;
            }


            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {

            var action = Request.Form["action"];
            if (action == "cancelwizard")
            {
                User user = _userService.GetUserByAuthId(User.Identity.Name);
                Organisation org = user.Organisation;
                org.WizardCancelled=true;
                _organisationService.UpdateOrganisations(org, user.Email);
                return RedirectToPage("/Dashboard");
            }
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            Organisation organisation = thisUser.Organisation;
            
            //update fields here if needed
            
            _organisationService.UpdateOrganisations(organisation, thisUser.Email);

            if (SelectedContract != null && !string.IsNullOrEmpty(SelectedContract.StatusName))
            {
                string redirectUrl = Url.Page("/contracts/Loader/Step4", new { id = SelectedContract.StatusName });
                return Redirect(redirectUrl);
            }
            else
            {
                // Handle the case where SelectedContract or StatusName is invalid
                ModelState.AddModelError(string.Empty, "Invalid contract status.");
                return Page();
            }
        }
        
    }
}
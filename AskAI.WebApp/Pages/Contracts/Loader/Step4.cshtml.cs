using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using RestSharp;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace AskAI.WebApp.Pages.Contracts.Loader
{
    [Authorize]
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class Step4Model : PageModel
    {
        private readonly SettingService _settingService;
        private readonly OrganisationService _organisationService;
        private readonly UserService _userService;
        private readonly IWebHostEnvironment _env;
        private readonly ContractService _contractService;
        
        public Step4Model(SettingService settingService, UserService userService, OrganisationService organisationService, IWebHostEnvironment env, ContractService contractService)
        {
            _settingService = settingService;
            _userService = userService;
            _organisationService = organisationService;
            _env = env;
            _contractService = contractService;
        }

        public DAL.Entities.Contract Contract { get; set; }
        public async Task<IActionResult> OnGetAIResultAsync(string? id)
        {
            User thisUser = _userService.GetUserByAuthId(User.Identity.Name);
            if (!thisUser.IsOrgAdmin)
            {
                return RedirectToPage("/Dashboard");
            }

            OpenAIService openAIService = new OpenAIService(_organisationService);
            var settings = _settingService.GetSettings();

            var organisation = _organisationService.GetOrganisation(thisUser.Organisation.Id,User.Identity.Name); 

            List<string> fileIds = new List<string>();
            List<AIDocument> documents = organisation.AIDocuments;
            string documentText = "";
            string firstDocRelPath="";
            foreach (AIDocument document in documents)
            {
                if (!string.IsNullOrEmpty(document.FileId))
                {
                    fileIds.Add(document.FileId);
                }

                // Extract document PDF content from DocumentPath
                var documentPath = Path.Combine(_env.WebRootPath, document.DocumentPath.TrimStart('\\'));
                firstDocRelPath = document.DocumentPath.Replace("\\", "/");
                if (System.IO.File.Exists(documentPath))
                {
                    try
                    {    
                            documentText += PdfExtractor.ExtractTextFromPdf(documentPath);
                            
                        
                    }
                    catch (Exception ex)
                    {
                        // Log the error or handle it as needed
                        Console.WriteLine($"Error extracting text from PDF: {ex.Message}");
                        // Optionally, you can rethrow the exception or handle it in another way
                        throw;
                    }
                }
                else
                {
                    // Handle the case where the file does not exist
                    Console.WriteLine($"The document at path {documentPath} was not found.");
                }

            }

            Console.WriteLine(documentText);

           

            //do some AI stuff here

            //create a new RestSharp client
            var client = new RestClient("https://api.openai.com/v1");
            client.AddDefaultHeader("Content-Type", "application/json");
            client.AddDefaultHeader("Authorization", "Bearer " + Encryption.Decrypt(settings.OpenAIKey));

            //create a new RestSharp request
            var request = new RestRequest("/chat/completions", Method.Post);
            request.AddJsonBody(new
            {
                model = "gpt-4o",
                temperature = 1,
                max_tokens = 2048,
                top_p = 1,
                frequency_penalty = 0,
                presence_penalty = 0,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are an expert in extracting data from a contract in the required contract_schema format."
                    },
                    new
                    {
                        role = "user",
                        content = documentText
                    }
                },
                response_format = new
                {
                    type = "json_schema",
                    json_schema = new
                    {
                        name = "contract_schema",
                        strict = true,
                        schema = new
                        {
                            type = "object",
                            properties = new
                            {
                                title = new { type = "string", description = "The title of the contract." },
                                commencementDate = new { type = "string", description = "The date when the contract commences. Attempt to format as YYYY-MM-dd" },
                                contractRenewals = new
                                {
                                    type = "array",
                                    description = "List of contract renewal options.",
                                    items = new
                                    {
                                        type = "object",
                                        properties = new
                                        {
                                            
                                            option = new { type = "string", description = "Description of the renewal option." },
                                            referenceNo = new { type = "string", description = "Reference number for the renewal option." },
                                            criteria = new { type = "string", description = "Criteria for the renewal option." },
                                            forecastDate = new { type = "string", description = "Forecast date for the renewal option. Attempt to format as YYYY-MM-dd" },
                                            optionLengthYears = new { type = "number", description = "Length of the renewal option in years." }
                                        },
                                        required = new[] {  "option", "referenceNo", "criteria", "forecastDate", "optionLengthYears" },
                                        additionalProperties = false
                                    }
                                },
                                isPerpetual = new { type = "boolean", description = "Indicates if the contract is perpetual." },
                                supplierName = new { type = "string", description = "Name of the supplier." },
                                supplierABN = new { type = "string", description = "Australian Business Number of the Supplier, this is in format of 00 000 000 000. " },
                                supplierContactName = new { type = "string", description = "Contact name for the supplier." },
                                customerContactName = new { type = "string", description = "Contact name for the customer." },
                                type = new { type = "string", description = "The type of contract." },
                                category = new { type = "string", description = "The category of the contract." },
                                term = new { type = "string", description = "The term of the contract." },
                                risk = new { type = "string", description = "The associated risk of the contract." },
                                paymentMethod = new { type = "string", description = "The payment method for the contract." },
                                scopeOfWork = new { type = "string", description = "Description of the scope of work." },
                                locationOfWork = new { type = "string", description = "Location where the work will be performed." },
                                fileNo = new { type = "string", description = "File number associated with the contract." },
                                warrantyTerms = new { type = "string", description = "Terms of the warranty associated with the contract." },
                                awardedByContactName = new { type = "string", description = "Contact name who awarded the contract." },
                                awardDate = new { type = "string", description = "Date the contract was awarded." },
                                estimatedCompletionDate = new { type = "string", description = "Estimated completion date for the contract.  Attempt to format as YYYY-MM-dd" },
                                contractSumExTax = new { type = "number", description = "Total contract sum excluding tax." },
                                agreementNumber = new { type = "string", description = "Agreement number for the contract." },
                                contractMilestones = new
                                {
                                    type = "array",
                                    description = "List of milestones for the contract.",
                                    items = new
                                    {
                                        type = "object",
                                        properties = new
                                        {
                                            milestoneNumber = new { type = "string", description = "Unique number of the milestone." },
                                            milestoneTitle = new { type = "string", description = "Title of the milestone." },
                                            plannedDate = new { type = "string", description = "Planned date for achieving the milestone.  Attempt to format as YYYY-MM-dd" },
                                            description = new { type = "string", description = "Description of the milestone." },
                                            amount = new { type = "number", description = "Amount associated with the milestone." }
                                        },
                                        required = new[] { "milestoneNumber", "milestoneTitle", "plannedDate", "description", "amount" },
                                        additionalProperties = false
                                    }
                                },
                                scheduleOfRates = new
                                {
                                    type = "array",
                                    description = "Schedule of rates associated with the contract.",
                                    items = new
                                    {
                                        type = "object",
                                        properties = new
                                        {
                                            itemNumber = new { type = "string", description = "Number of the item in the schedule." },
                                            itemTitle = new { type = "string", description = "Title of the item in the schedule." },
                                            quantity = new { type = "number", description = "Quantity of the item." },
                                            rate = new { type = "number", description = "Rate for the item." }
                                        },
                                        required = new[] { "itemNumber", "itemTitle", "quantity", "rate" },
                                        additionalProperties = false
                                    }
                                }
                            },
                            required = new[]
                            {
                                "title", "commencementDate", "contractRenewals", "isPerpetual", "supplierName", "supplierABN", "supplierContactName",
                                "customerContactName", "type", "category", "term", "risk", "paymentMethod", "scopeOfWork", "locationOfWork",
                                "fileNo", "warrantyTerms", "awardedByContactName", "awardDate", "estimatedCompletionDate", "contractSumExTax",
                                "agreementNumber", "contractMilestones", "scheduleOfRates"
                            },
                            additionalProperties = false
                        }
                    }
                }
            });

            //execute the request
            var response = client.Execute(request);
            if (response.IsSuccessful)
            {
                var jsonResponse = JObject.Parse(response.Content);
                
                try
                {
                    var orgupdate = thisUser.Organisation;
                    var aiFiles = orgupdate.AIDocuments;
                    // Create a separate list to store documents to be removed
                    var documentsToRemove = new List<AIDocument>();

                    // Iterate over the original list and add documents to the separate list
                    foreach (AIDocument doc in aiFiles)
                    {
                        documentsToRemove.Add(doc);
                    }
                    // Remove the documents after the iteration is complete
                    foreach (AIDocument doc in documentsToRemove)
                    {
                        _organisationService.RemoveFile(orgupdate.Id, doc);
                    }

                    Contract = JsonConvert.DeserializeObject<DAL.Entities.Contract>(jsonResponse["choices"][0]["message"]["content"].ToString());
                    Console.WriteLine("Success: " + jsonResponse);
                    Contract.Organisation = thisUser.Organisation;
                    Contract.FirstDocumentPath = firstDocRelPath;
                    Contract.SelectedContractId = string.IsNullOrEmpty(id) ? "" : id;
                    Contract.CreatedDate = DateTime.UtcNow;
                    _contractService.CreateContract(Contract, User.Identity.Name);

                    

                    return new JsonResult(Contract);

                }
                catch(Exception ex){
                    Console.WriteLine(ex.Message);
                    return new JsonResult(new { error = ex.Message, response = jsonResponse });
                }
                
            }
            else
            {
                //handle error
                return new JsonResult(new { error = response.Content });

            }


            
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
            
            
            return RedirectToPage("Step4");
        }
       
    }
}
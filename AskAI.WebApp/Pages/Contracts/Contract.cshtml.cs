using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Entities;
using AskAI.DAL.Models;
using AskAI.DAL.Services;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace AskAI.WebApp.Pages.Contract
{
    [Authorize]

    public class ContractModel : PageModel
    {
        private readonly ContractService _ContractService;
        private readonly UserService _userService;
        
        [BindProperty(SupportsGet = true)]
        public Guid? Id { get; set; }
        
        [BindProperty]
        public DAL.Entities.Contract Contract { get; set; }
        public List<DAL.Entities.Contract> RCContracts { get; set; }

        public ContractModel(ContractService ContractService, UserService userService)
        {
            _ContractService = ContractService;
            _userService = userService;
        }
        public void OnGet(string? id)
        {
            if (id != null)
            {
                //edit mode
                var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
                DAL.Entities.Contract contract = _ContractService.GetContract(Guid.Parse(id),User.Identity.Name);

                Contract = contract;

                LoadContracts();
            }
        }
        private void LoadContracts()
        {

            
            var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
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

                RCContracts = contracts;
            }
        }

        public async Task<IActionResult> OnPost(string? id)
        {
            var action = Request.Form["action"];

            if (string.Equals(action, "delete", StringComparison.OrdinalIgnoreCase))
            {
                //delete
                Guid guid = Guid.Parse(id);
                _ContractService.DeleteContract(guid,User.Identity.Name);
                return RedirectToPage("Index");
            }

           
           // Contract Milestones
            var milestones = new List<ContractMilestone>();
            var milestoneData = new Dictionary<int, ContractMilestone>();
            
            foreach (var key in Request.Form.Keys)
            {
                // Check if the key matches the pattern MilestoneItems[INDEX].FieldName
                var match = Regex.Match(key, @"MilestoneItems\[(?<index>\d+)\]\.(?<field>\w+)");
                if (match.Success)
                {
                    var indexString = match.Groups["index"].Value;
                    var fieldName = match.Groups["field"].Value;

                    if (int.TryParse(indexString, out int index))
                    {
                        if (!milestoneData.ContainsKey(index))
                        {
                            milestoneData[index] = new ContractMilestone { Id = Guid.NewGuid() };
                        }

                        var milestone = milestoneData[index];
                        // Assign the value to the appropriate field
                        switch (fieldName)
                        {
                            case "MilestoneNumber":
                                milestone.MilestoneNumber = Request.Form[key];
                                break;
                            case "MilestoneTitle":
                                milestone.MilestoneTitle = Request.Form[key];
                                break;
                            case "PlannedDate":
                                milestone.PlannedDate =  Request.Form[key];
                                break;
                            case "Description":
                                milestone.Description = Request.Form[key];
                                break;
                            case "Amount":
                                if (decimal.TryParse(Request.Form[key], out var amount))
                                {
                                    milestone.Amount = amount;
                                }
                                else{
                                    milestone.Amount = 0;
                                }
                                break;
                        }
                    }
                }
            }

            milestones = milestoneData.Values.ToList();
            Contract.ContractMilestones = milestones;

            // Contract Renewals
            var renewals = new List<DAL.Entities.ContractRenewal>();
            var renewalData = new Dictionary<int, DAL.Entities.ContractRenewal>();
            
            foreach (var key in Request.Form.Keys)
            {
                // Check if the key matches the pattern MilestoneItems[INDEX].FieldName
                var match = Regex.Match(key, @"RenewalItems\[(?<index>\d+)\]\.(?<field>\w+)");
                if (match.Success)
                {
                    var indexString = match.Groups["index"].Value;
                    var fieldName = match.Groups["field"].Value;

                    if (int.TryParse(indexString, out int index))
                    {
                        if (!renewalData.ContainsKey(index))
                        {
                            renewalData[index] = new DAL.Entities.ContractRenewal { Id = Guid.NewGuid() };
                        }

                        var renewal = renewalData[index];
                        // Assign the value to the appropriate field
                        switch (fieldName)
                        {
                            case "Option":
                                renewal.Option = Request.Form[key];
                                break;
                            case "ReferenceNo":
                                renewal.ReferenceNo = Request.Form[key];
                                break;
                            case "Criteria":
                                renewal.Criteria =  Request.Form[key];
                                break;
                            case "ForecastDate":
                                renewal.ForecastDate = Request.Form[key];
                                break;
                            case "OptionLengthYears":
                                if (int.TryParse(Request.Form[key], out var years))
                                {
                                    renewal.OptionLengthYears = years;
                                }
                                else{
                                    renewal.OptionLengthYears = 0;
                                }
                                break;
                        }
                    }
                }
            }

            renewals = renewalData.Values.ToList();
            Contract.ContractRenewals = renewals;

            // Contract SoRs
            var schedules = new List<ScheduleOfRate>();
            var scheduleData = new Dictionary<int, ScheduleOfRate>();
            
            foreach (var key in Request.Form.Keys)
            {
                // Check if the key matches the pattern MilestoneItems[INDEX].FieldName
                var match = Regex.Match(key, @"ScheduleItems\[(?<index>\d+)\]\.(?<field>\w+)");
                if (match.Success)
                {
                    var indexString = match.Groups["index"].Value;
                    var fieldName = match.Groups["field"].Value;

                    if (int.TryParse(indexString, out int index))
                    {
                        if (!scheduleData.ContainsKey(index))
                        {
                            scheduleData[index] = new ScheduleOfRate { Id = Guid.NewGuid() };
                        }

                        var schedule = scheduleData[index];
                        // Assign the value to the appropriate field
                        switch (fieldName)
                        {
                            case "ItemNumber":
                                schedule.ItemNumber = Request.Form[key];
                                break;
                            case "ItemTitle":
                                schedule.ItemTitle = Request.Form[key];
                                break;
                            case "Quantity":
                                if (decimal.TryParse(Request.Form[key], out var qty))
                                {
                                    schedule.Quantity = qty;
                                }
                                else{
                                    schedule.Quantity = 0;
                                }
                                break;
                            case "Rate":
                                if (decimal.TryParse(Request.Form[key], out var rate))
                                {
                                    schedule.Rate = rate;
                                }
                                else{
                                    schedule.Rate = 0;
                                }
                                break;
                        }
                    }
                }
            }

            schedules = scheduleData.Values.ToList();
            Contract.ScheduleOfRates = schedules;


            Contract.Organisation = _userService.GetUserByAuthId(User.Identity.Name).Organisation;
            Contract.CreatedDate = DateTime.UtcNow;
            Contract.SelectedContractId=Contract.SelectedContractId;
            Contract.Id = Guid.Parse(id);
            _ContractService.UpdateContract(Contract,User.Identity.Name);

            if (string.Equals(action, "publish", StringComparison.OrdinalIgnoreCase))
            {
                var thisUser = _userService.GetUserByAuthId(User.Identity.Name);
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


                //handle the supplier
                //check if supplier exists 
                var supplierRequest = new RestRequest("/api/Supplier/GetSuppliersByNameOrAbnOrCreditorNo?name=" + Contract.SupplierName, Method.Get);
                supplierRequest.AddHeader("Authorization", $"Bearer {token}");
                var supplierResponse = client.Execute(supplierRequest);
                

                //if response code is 404 then create the supplier, otherwise use the existing supplier which is the supplierId property
                if(supplierResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    //create the supplier by dynamically creating a supplier object.
                    var supplier = new {
                        supplierName = Contract.SupplierName,
                        comments = "Created via AI",
                        abn=Contract.SupplierABN,
                        notCurrent=false,
                        RCTI=false,
                        paysTBASubscription=false
                    };
                    var createSupplierRequest = new RestRequest("/api/Supplier", Method.Post);
                    createSupplierRequest.AddHeader("Authorization", $"Bearer {token}");
                    createSupplierRequest.AddJsonBody(supplier);
                    var createSupplierResponse = client.Execute(createSupplierRequest);
                    var createSupplierJson = JObject.Parse(createSupplierResponse.Content);
                    Contract.SupplierID = int.Parse(createSupplierJson["supplierID"].ToString());
                }
                else
                {
                    var supplierResponseJson = JArray.Parse(supplierResponse.Content);
                    var firstSupplier = supplierResponseJson.First;
                    Contract.SupplierID = int.Parse(firstSupplier["supplierID"].ToString());
                }



                var GeneratedRCContractID = 0;
                var GeneratedRCContractNumber = "";

                if(Contract.SelectedContractId != null)
                {
                    //this will be an update to an existing contract so use the get to load the existing into the model, then update fields as required.  
                    var contractsGetRequest = new RestRequest("/api/contract/"+Contract.SelectedContractId, Method.Get);
                    contractsGetRequest.AddHeader("Authorization", $"Bearer {token}");
                    var getContractResponse = client.Execute(contractsGetRequest);
                    var getContractJson = JObject.Parse(getContractResponse.Content);
                    // load the contract to a generic object
                    GeneratedRCContractID = int.Parse(getContractJson["contractId"].ToString());
                    // use newtonsoft to deserialize to the RCContract object
                    var rcContract = JsonConvert.DeserializeObject<DAL.Models.RCContract>(getContractResponse.Content);
                    GeneratedRCContractNumber = rcContract.contractNumber;

                    rcContract.title = Contract.Title==null ? "" : Contract.Title.Length>150?Contract.Title.Substring(0,150):Contract.Title;
                    rcContract.supplierId = Contract.SupplierID;
                    rcContract.supplierContactName = Contract.SupplierContactName;
                    rcContract.type = Contract.Type;
                    rcContract.category = Contract.Category;
                    rcContract.term = Contract.Term==null ? "" : Contract.Term.Length>50?Contract.Term.Substring(0,50): Contract.Term;
                    rcContract.risk = Contract.Risk==null ? "" : Contract.Risk.Length>50?Contract.Risk.Substring(0,50):Contract.Risk;
                    rcContract.paymentMethod = Contract.PaymentMethod==null ? "" : Contract.PaymentMethod.Length>50?Contract.PaymentMethod.Substring(0,50):Contract.PaymentMethod;
                    rcContract.scopeOfWork = Contract.ScopeOfWork;
                    rcContract.locationOfWork = Contract.LocationOfWork;
                    rcContract.fileNo = Contract.FileNo;
                    rcContract.warrantyTerms = Contract.WarrantyTerms==null ? "" : Contract.WarrantyTerms.Length>50 ? Contract.WarrantyTerms.Substring(0,50) : Contract.WarrantyTerms;
                    rcContract.commencementDate = DateTime.Parse(Contract.CommencementDate);
                    rcContract.estimatedCompletionDate = DateTime.Parse(Contract.EstimatedCompletionDate);
                    rcContract.awardDate = DateTime.Parse(Contract.AwardDate);
                    rcContract.contractSumExTax = Contract.ContractSumExTax;
                    rcContract.agreementNumber = Contract.AgreementNumber==null?"":Contract.AgreementNumber.Length>10?Contract.AgreementNumber.Substring(0,10):Contract.AgreementNumber;                    rcContract.fileNo = Contract.FileNo;
                    // rcContract.businessLevel1Name="Default";
                    // rcContract.businessLevel2Name="Default";
                    // rcContract.businessLevel3Name="Default";
                    // rcContract.status="Current";
                    // rcContract.buySell="Buy Contract";
                    // rcContract.cnPre="_CON";
                    // rcContract.cnSuf="";
                    rcContract.contractRenewals = new List<DAL.Models.ContractRenewal>();


                    foreach (var renewal in Contract.ContractRenewals)
                    {
                        var rcRenewal = new DAL.Models.ContractRenewal();
                        rcRenewal.option = renewal.Option==null?"":renewal.Option.Length>1024?renewal.Option.Substring(0,1024):renewal.Option;
                        rcRenewal.referenceNo = renewal.ReferenceNo==null?"":renewal.ReferenceNo.Length>50?renewal.ReferenceNo.Substring(0,50):renewal.ReferenceNo;
                        rcRenewal.criteria = renewal.Criteria==null?"":renewal.Criteria.Length>4000?renewal.Criteria.Substring(0,4000):renewal.Criteria;
                        rcRenewal.dateEntered = DateTime.Now;
                        rcRenewal.forecastDate = DateTime.Parse(renewal.ForecastDate);
                        rcRenewal.optionLengthYears = renewal.OptionLengthYears;
                        rcContract.contractRenewals.Add(rcRenewal);
                    }


                    var createContractRequest = new RestRequest("/api/contract/" + Contract.SelectedContractId, Method.Put);
                    createContractRequest.AddHeader("Authorization", $"Bearer {token}");
                    createContractRequest.AddJsonBody(rcContract);
                    var createContractResponse = client.Execute(createContractRequest);
                    var createContractJson = JObject.Parse(createContractResponse.Content);
                    GeneratedRCContractID = int.Parse(createContractJson["contractId"].ToString());
                    GeneratedRCContractNumber = createContractJson["contractNumber"].ToString();

                }
                else
                {
                    var rcContract = new DAL.Models.RCContract();
                    rcContract.supplierId = Contract.SupplierID;
                    rcContract.title = Contract.Title==null ? "" : Contract.Title.Length>150?Contract.Title.Substring(0,150):Contract.Title;
                    rcContract.contractNumber = Contract.AgreementNumber;
                    // rcContract.contact1Name = Contract.CustomerContactName;
                    rcContract.supplierContactName = Contract.SupplierContactName;
                    rcContract.type = Contract.Type;
                    rcContract.category = Contract.Category;
                    rcContract.term = Contract.Term==null ? "" : Contract.Term.Length>50?Contract.Term.Substring(0,50): Contract.Term;
                    rcContract.risk = Contract.Risk==null ? "" : Contract.Risk.Length>50?Contract.Risk.Substring(0,50):Contract.Risk;
                    rcContract.paymentMethod = Contract.PaymentMethod==null ? "" : Contract.PaymentMethod.Length>50?Contract.PaymentMethod.Substring(0,50):Contract.PaymentMethod;
                    rcContract.scopeOfWork = Contract.ScopeOfWork;
                    rcContract.locationOfWork = Contract.LocationOfWork;
                    rcContract.fileNo = Contract.FileNo;
                    rcContract.warrantyTerms = Contract.WarrantyTerms==null ? "" : Contract.WarrantyTerms.Length>50?Contract.WarrantyTerms.Substring(0,50):Contract.WarrantyTerms;
                    rcContract.commencementDate = DateTime.Parse(Contract.CommencementDate);
                    rcContract.estimatedCompletionDate = DateTime.Parse(Contract.EstimatedCompletionDate);
                    rcContract.awardDate = DateTime.Parse(Contract.AwardDate);
                    rcContract.contractSumExTax = Contract.ContractSumExTax;
                    rcContract.agreementNumber = Contract.AgreementNumber==null?"":Contract.AgreementNumber.Length>10?Contract.AgreementNumber.Substring(0,10):Contract.AgreementNumber;
                    rcContract.fileNo = Contract.FileNo;
                    rcContract.businessLevel1Name="Default";
                    rcContract.businessLevel2Name="Default";
                    rcContract.businessLevel3Name="Default";
                    rcContract.status="Current";
                    rcContract.buySell="Buy Contract";
                    rcContract.cnPre="_CON";
                    rcContract.cnSuf="";
                    rcContract.contractRenewals = new List<DAL.Models.ContractRenewal>();


                    foreach (var renewal in Contract.ContractRenewals)
                    {
                        var rcRenewal = new DAL.Models.ContractRenewal();
                        rcRenewal.option = renewal.Option==null?"":renewal.Option.Length>1024?renewal.Option.Substring(0,1024):renewal.Option;
                        rcRenewal.referenceNo = renewal.ReferenceNo==null?"":renewal.ReferenceNo.Length>50?renewal.ReferenceNo.Substring(0,50):renewal.ReferenceNo;
                        rcRenewal.criteria = renewal.Criteria==null?"":renewal.Criteria.Length>4000?renewal.Criteria.Substring(0,4000):renewal.Criteria;
                        rcRenewal.dateEntered = DateTime.Now;
                        rcRenewal.forecastDate = DateTime.Parse(renewal.ForecastDate);
                        rcRenewal.optionLengthYears = renewal.OptionLengthYears;
                        rcContract.contractRenewals.Add(rcRenewal);
                    }


                    var createContractRequest = new RestRequest("/api/contract", Method.Post);
                    createContractRequest.AddHeader("Authorization", $"Bearer {token}");
                    createContractRequest.AddJsonBody(rcContract);
                    var createContractResponse = client.Execute(createContractRequest);
                    var createContractJson = JObject.Parse(createContractResponse.Content);
                    GeneratedRCContractID = int.Parse(createContractJson["contractId"].ToString());
                    GeneratedRCContractNumber = createContractJson["contractNumber"].ToString();
                }

                //save milestones
                foreach (var milestone in Contract.ContractMilestones)
                {
                    var rcMilestone = new DAL.Models.RCMilestone();
                    rcMilestone.name = milestone.MilestoneTitle;
                    rcMilestone.description = milestone.Description;
                    rcMilestone.milestoneDate = DateTime.Parse(milestone.PlannedDate);
                    rcMilestone.amount = milestone.Amount;
                    rcMilestone.contractId = GeneratedRCContractID;

                    var createMilestoneRequest = new RestRequest("/api/ContractMilestone", Method.Post);
                    createMilestoneRequest.AddHeader("Authorization", $"Bearer {token}");
                    createMilestoneRequest.AddJsonBody(rcMilestone);
                    var createMilestoneResponse = client.Execute(createMilestoneRequest);
                    var createMilestoneJson = JObject.Parse(createMilestoneResponse.Content);
                }

                //save SoRs
                var soritemcount = 0;
                foreach (var schedule in Contract.ScheduleOfRates)
                {
                    var rcSchedule = new DAL.Models.RCSoR();
                    rcSchedule.contractNumber = GeneratedRCContractNumber;
                    rcSchedule.number = schedule.ItemNumber;
                    rcSchedule.itemNo = soritemcount++;
                    rcSchedule.item= schedule.ItemTitle;
                    rcSchedule.categoryName="Goods";
                    rcSchedule.estimateQuantity=schedule.Quantity;
                    rcSchedule.estimateRate=schedule.Rate;
                    rcSchedule.actualQuantity=schedule.Quantity;
                    rcSchedule.actualRate=schedule.Rate;
                    rcSchedule.schedulePeriodForCreate = new DAL.Models.SchedulePeriodForCreate();
                    rcSchedule.schedulePeriodForCreate.applyFromBase=false;
                    rcSchedule.schedulePeriodForCreate.cpi=0;
                    rcSchedule.schedulePeriodForCreate.name="Default";
                    rcSchedule.schedulePeriodForCreate.roundTo2Decimal=false;

                    var createSoRRequest = new RestRequest("/api/ScheduleOfRate", Method.Post);
                    createSoRRequest.AddHeader("Authorization", $"Bearer {token}");
                    createSoRRequest.AddJsonBody(rcSchedule);
                    var createSoRResponse = client.Execute(createSoRRequest);
                    var createSoRJson = JObject.Parse(createSoRResponse.Content);
                    
                }

                Contract.PublishedContractID = GeneratedRCContractID;
                Contract.PublishedContractNumber = GeneratedRCContractNumber;
                _ContractService.UpdateContract(Contract,User.Identity.Name);

            }
            return RedirectToPage("/Contracts/Index");
        }
    }
}
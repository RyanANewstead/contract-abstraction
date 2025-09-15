using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Entities
{
    public class Contract
    {
        public Guid Id { get; set; }
        public int ContractID { get; set; } //property for returning contracts
        public string? ContractNumber{get;set;}  //property for returning contracts
        public string? ContractDesc{get;set;}//property for returning contracts
        public int SupplierID{get;set;}//property for returning contracts
        public Organisation Organisation { get; set; }
        public string? Title { get; set; }
        public string? CommencementDate { get; set; }
        public List<ContractRenewal> ContractRenewals { get; set; }
        public bool IsPerpetual { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierABN { get; set; }
        public string? SupplierContactName { get; set; }
        public string? CustomerContactName { get; set; }
        public string? Type { get; set; }
        public string? Category { get; set; }
        public string? Term { get; set; }
        public string? Risk { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ScopeOfWork { get; set; }
        public string? LocationOfWork { get; set; }
        public string? FileNo { get; set; }
        public string? WarrantyTerms { get; set; }
        public string? AwardedByContactName { get; set; }
        public string? AwardDate { get; set; }
        public string? EstimatedCompletionDate { get; set; }
        public decimal ContractSumExTax { get; set; }
        public string? AgreementNumber { get; set; }
        public List<ContractMilestone> ContractMilestones { get; set; }
        public List<ScheduleOfRate> ScheduleOfRates { get; set; }
        public string? FirstDocumentPath { get; set; }
        public string? SelectedContractId { get; set; }
        public DateTime CreatedDate { get; set; }
        
        public int PublishedContractID{get;set;}
        public string? PublishedContractNumber{get;set;}
    }

    public class ContractRenewal
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string? Option { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Criteria { get; set; }
        public string? ForecastDate { get; set; }
        public int OptionLengthYears { get; set; }
    }

    public class ContractMilestone
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string? MilestoneNumber { get; set; }
        public string? MilestoneTitle { get; set; }
        public string? PlannedDate { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
    }

    public class ScheduleOfRate
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string? ItemNumber { get; set; }
        public string? ItemTitle { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
    }
}

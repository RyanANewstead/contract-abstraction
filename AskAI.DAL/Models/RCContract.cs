using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Models
{
    public class RCContract
    {
        public int contractId { get; set; }
        public string multiSelect1Name { get; set; }
        public string multiSelect2Name { get; set; }
        public string multiSelect3Name { get; set; }
        public string multiSelect4Name { get; set; }
        public string multiSelect5Name { get; set; }
        public string multiSelect6Name { get; set; }
        public string multiSelect7Name { get; set; }
        public string multiSelect8Name { get; set; }
        public string multiSelect9Name { get; set; }
        public string multiSelect10Name { get; set; }
        public string multiSelect11Name { get; set; }
        public string multiSelect12Name { get; set; }
        public string multiSelect13Name { get; set; }
        public string multiSelect14Name { get; set; }
        public string multiSelect15Name { get; set; }
        public string multiSelect16Name { get; set; }
        public List<string> multiSelect1Values { get; set; }
        public List<string> multiSelect2Values { get; set; }
        public List<string> multiSelect3Values { get; set; }
        public List<string> multiSelect4Values { get; set; }
        public List<string> multiSelect5Values { get; set; }
        public List<string> multiSelect6Values { get; set; }
        public List<string> multiSelect7Values { get; set; }
        public List<string> multiSelect8Values { get; set; }
        public List<string> multiSelect9Values { get; set; }
        public List<string> multiSelect10Values { get; set; }
        public List<string> multiSelect11Values { get; set; }
        public List<string> multiSelect12Values { get; set; }
        public List<string> multiSelect13Values { get; set; }
        public List<string> multiSelect14Values { get; set; }
        public List<string> multiSelect15Values { get; set; }
        public List<string> multiSelect16Values { get; set; }
        public List<ContractRenewal> contractRenewals { get; set; }
        public bool isPerpetual { get; set; }
        public string title { get; set; }
        public string cnPre { get; set; }
        // public int cn { get; set; }
        public string cnSuf { get; set; }
        public string contractNumber { get; set; }
        public int supplierId { get; set; }
        public string status { get; set; }
        public string formOfContract { get; set; }
        public string buySell { get; set; }
        public bool panelContract { get; set; }
        public int contact1Id { get; set; }
        public int contact2Id { get; set; }
        public int contact3Id { get; set; }
        public int contact4Id { get; set; }
        public int supplierContactId { get; set; }
        public string contact1Name { get; set; }
        public string contact2Name { get; set; }
        public string contact3Name { get; set; }
        public string contact4Name { get; set; }
        public string supplierContactName { get; set; }
        public string type { get; set; }
        public string category { get; set; }
        public string contractSubCategory { get; set; }
        public string term { get; set; }
        public string asset { get; set; }
        public string ipOwnership { get; set; }
        public string region { get; set; }
        public string catchmentArea { get; set; }
        public string risk { get; set; }
        public string configuration { get; set; }
        public bool checkbox1 { get; set; }
        public bool inHouse { get; set; }
        public bool checkbox2 { get; set; }
        public bool buyLocal { get; set; }
        public bool checkbox3 { get; set; }
        public bool portableLongServiceLeave { get; set; }
        public bool checkbox4 { get; set; }
        public bool embeddedDerivative { get; set; }
        public bool confidential { get; set; }
        public bool disclosed { get; set; }
        public bool checkbox5 { get; set; }
        public bool rcti { get; set; }
        public string paymentMethod { get; set; }
        public string enterpriseType { get; set; }
        public string enterpriseCategory { get; set; }
        public int parentContractId { get; set; }
        public string scopeOfWork { get; set; }
        public string locationOfWork { get; set; }
        public string purchaseOrderNo { get; set; }
        public string fileNo { get; set; }
        public string replacesContract { get; set; }
        public string warrantyTerms { get; set; }
        public string website { get; set; }
        public List<RemoteArea> remoteAreas { get; set; }
        public List<ContractProject> contractProjects { get; set; }
        public int masterAuthorityId { get; set; }
        public string businessLevel1Name { get; set; }
        public string businessLevel2Name { get; set; }
        public string businessLevel3Name { get; set; }
        public int businessLevel3Id { get; set; }
        public int awardedById { get; set; }
        public string daNumber { get; set; }
        public DateTime? awardDate { get; set; }
        // public DateTime letterOfAcceptance { get; set; }
        // public DateTime dateOfReceiptContractManagementPlan { get; set; }
        // public DateTime dateOfApprovalContractManagementPlan { get; set; }
        // public DateTime dateOfApprovalContractAdminPlan { get; set; }
        // public DateTime possessionOfSite { get; set; }
        // public DateTime accessToSite { get; set; }
        public DateTime commencementDate { get; set; }
        public decimal periodYears { get; set; }
        public decimal periodMonths { get; set; }
        public decimal periodWeeks { get; set; }
        public decimal periodDays { get; set; }
        // public DateTime originalCompletionDate { get; set; }
        // public DateTime revisedCompletionDate { get; set; }
        public DateTime? estimatedCompletionDate { get; set; }
        // public DateTime earlyTerminationDate { get; set; }
        // public DateTime practicalCompletion { get; set; }
        public decimal defectsPeriodYears { get; set; }
        // public int defectsPeriodMonths { get; set; }
        // public int defectsPeriodWeeks { get; set; }
        // public int defectsPeriodDays { get; set; }
        // public DateTime finalCompletion { get; set; }
        // public DateTime finalCertificate { get; set; }
        // public DateTime reportOnContractor { get; set; }
        // public DateTime reportOnConsultant { get; set; }
        // public DateTime contractCompletionReportDue { get; set; }
        // public DateTime contractCompletionReportReceived { get; set; }
        // public DateTime modifiedDate { get; set; }
        public bool debriefRequired { get; set; }
        public decimal weeklyLiquidatedDamages { get; set; }
        public decimal contractBudgetExTax { get; set; }
        public decimal contractSumExTax { get; set; }
        public decimal revisedContractSumExTax { get; set; }
        public decimal revisedContractSumTax { get; set; }
        public decimal revisedContractSumIncTax { get; set; }
        public decimal contractForecastExTax { get; set; }
        public string forecastComment { get; set; }
        public string taxStatus { get; set; }
        public string taxCode { get; set; }
        public string accountNo { get; set; }
        public string currency { get; set; }
        public bool stopPayments { get; set; }
        public bool allowPaymentExceedExpenditure { get; set; }
        public bool scheduleItemRateEditable { get; set; }
        public string taxIncOrExc { get; set; }
        // public int? supplierAddressId { get; set; }
        public string agreementNumber { get; set; }
        public string contractClassification1 { get; set; }
        public string contractClassification2 { get; set; }
        public string contractClassification3 { get; set; }
        public string contractLeasePropertyName { get; set; }

    }
    public class ContractProject
    {
        public int contractId { get; set; }
        public int projectId { get; set; }
        public int programStageId { get; set; }
        public int value { get; set; }
    }

    public class ContractRenewal
    {
        public int id { get; set; }
        public string option { get; set; }
        public string referenceNo { get; set; }
        public string criteria { get; set; }
        public DateTime dateEntered { get; set; }
        public DateTime forecastDate { get; set; }
        // public DateTime exerciseDate { get; set; }
        public int optionLengthYears { get; set; }
        // public int optionLengthMonths { get; set; }
        // public int optionLengthWeeks { get; set; }
        // public int optionLengthDays { get; set; }
        public bool autoExercise { get; set; }
    }

    public class RemoteArea
    {
        public int remoteAreaID { get; set; }
        public string remoteAreaName { get; set; }
    }
}

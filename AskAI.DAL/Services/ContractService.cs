using Microsoft.EntityFrameworkCore;
using AskAI.DAL.DatabaseContexts;
using AskAI.DAL.Entities;
using AskAI.DAL.Migrations;
using AskAI.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Services
{
    public class ContractService
    {
        private readonly DatabaseContext _dbContext;
        public ContractService() { }
        public ContractService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Contract> GetContracts(Guid organisationId)
        {
           
            return _dbContext.Contracts.Include(o=>o.Organisation).ToList().Where(x=>x.Organisation.Id==organisationId).ToList();
        }

        public Contract GetContract(Guid ContractID,string? UserName)
        {
            Contract Contract = _dbContext.Contracts
            .Include(o => o.Organisation)
            .Include(o => o.ContractRenewals)
            .Include(o => o.ContractMilestones)
            .Include(o => o.ScheduleOfRates)
            .FirstOrDefault(x => x.Id == ContractID);
            
            if(UserName!=null)
            {
                AuditService auditService = new AuditService(_dbContext);
                auditService.CreateAuditFromObject(Contract, null, "Contract", Contract.Id.ToString(), Contract.Organisation, UserName,"View");
            }
            
            return Contract;
        }
        public Contract UpdateContract(Contract contract, string UserName)
        {
            var existingContract = _dbContext.Contracts
                .Include(o => o.Organisation)
                .Include(o => o.ContractRenewals)
                .Include(o => o.ContractMilestones)
                .Include(o => o.ScheduleOfRates)
                .FirstOrDefault(x => x.Id == contract.Id);

            if (existingContract == null)
            {
                throw new Exception("Contract not found.");
            }

            // Update the contract properties
            existingContract.Title = contract.Title;
            existingContract.CommencementDate = contract.CommencementDate;
            existingContract.IsPerpetual = contract.IsPerpetual;
            existingContract.SupplierName = contract.SupplierName;
            existingContract.SupplierABN = contract.SupplierABN;
            existingContract.SupplierContactName = contract.SupplierContactName;
            existingContract.CustomerContactName = contract.CustomerContactName;
            existingContract.Type = contract.Type;
            existingContract.Category = contract.Category;
            existingContract.Term = contract.Term;
            existingContract.Risk = contract.Risk;
            existingContract.PaymentMethod = contract.PaymentMethod;
            existingContract.ScopeOfWork = contract.ScopeOfWork;
            existingContract.LocationOfWork = contract.LocationOfWork;
            existingContract.FileNo = contract.FileNo;
            existingContract.WarrantyTerms = contract.WarrantyTerms;
            existingContract.AwardedByContactName = contract.AwardedByContactName;
            existingContract.AwardDate = contract.AwardDate;
            existingContract.EstimatedCompletionDate = contract.EstimatedCompletionDate;
            existingContract.ContractSumExTax = contract.ContractSumExTax;
            existingContract.AgreementNumber = contract.AgreementNumber;
            existingContract.PublishedContractID = contract.PublishedContractID;
            existingContract.PublishedContractNumber = contract.PublishedContractNumber;

            //delete existing milestones for this contract
            foreach (var milestone in existingContract.ContractMilestones.ToList())
            {
                _dbContext.Entry(milestone).State = EntityState.Deleted;

            }
            //delte existing schedule of rates for this contract
            foreach (var scheduleOfRate in existingContract.ScheduleOfRates.ToList())
            {
                _dbContext.Entry(scheduleOfRate).State = EntityState.Deleted;
            }
            //delete existing contract renewals for this contract
            foreach (var contractRenewal in existingContract.ContractRenewals.ToList())
            {
                _dbContext.Entry(contractRenewal).State = EntityState.Deleted;
            }
            

            _dbContext.Update(existingContract);
            _dbContext.SaveChanges();
            
            // Add the new milestones
            foreach (var milestone in contract.ContractMilestones)
            {
                milestone.ContractId = existingContract.Id;
                _dbContext.Add(milestone);
                _dbContext.SaveChanges();
            }
            // Add the new schedule of rates
            foreach (var scheduleOfRate in contract.ScheduleOfRates)
            {
                scheduleOfRate.ContractId = existingContract.Id;
                _dbContext.Add(scheduleOfRate);
                _dbContext.SaveChanges();
            }
            // Add the new contract renewals
            foreach (var contractRenewal in contract.ContractRenewals)
            {
                contractRenewal.ContractId = existingContract.Id;
                _dbContext.Add(contractRenewal);
                _dbContext.SaveChanges();
            }

            return existingContract;
        }
        public Contract CreateContract(Contract contract,string UserName)
        {

            _dbContext.Add(contract);
            _dbContext.SaveChanges();

            return contract;
        }
        public string DeleteContract(Guid ContractID,string? UserName)
        {
            try
            {
                Contract Contract = _dbContext.Contracts
                .Include(o => o.Organisation)
                .Include(o => o.ContractRenewals)
                .Include(o => o.ContractMilestones)
                .Include(o => o.ScheduleOfRates)
                
                .FirstOrDefault(x => x.Id == ContractID);
                _dbContext.Contracts.Remove(Contract);
                _dbContext.SaveChanges();
                AuditService auditService = new AuditService(_dbContext);
                auditService.CreateAuditFromObject(Contract, null, "Contract", Contract.Id.ToString(), Contract.Organisation, UserName, "Delete");
                return "Successfully Deleted Contract";
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }
    }
}

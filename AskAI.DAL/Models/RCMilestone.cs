using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Models
{
    public class RCMilestone
    {

        public string name { get; set; }
        public string description { get; set; }
        // public string occurrence { get; set; }
        public DateTime milestoneDate { get; set; }
        // public DateTime milestoneActualDate { get; set; }
        // public bool isParent { get; set; }
        // public int sortOrder { get; set; }
        public decimal amount { get; set; }
        // public int statusId { get; set; }
        // public bool complete { get; set; }
        // public string dependency { get; set; }
        // public DateTime effectiveDate { get; set; }
        // public DateTime startDate { get; set; }
        // public int templateId { get; set; }
        // public int parentMilestoneId { get; set; }
        // public string responsible { get; set; }
        // public int responsibeId { get; set; }
        // public bool notApplicable { get; set; }
        // public string status { get; set; }
        public int contractId { get; set; }
    }
}
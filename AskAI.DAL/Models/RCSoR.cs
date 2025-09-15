using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Models
{
    public class RCSoR
    {

        public SchedulePeriodForCreate schedulePeriodForCreate { get; set; }
        public string contractNumber { get; set; }
        public string number { get; set; }
        public int itemNo { get; set; }
        public string item { get; set; }
        public string units { get; set; }
        public string notes { get; set; }
        public string text1 { get; set; }
        public string text2 { get; set; }
        public string categoryName { get; set; }
        public decimal estimateQuantity { get; set; }
        public decimal estimateRate { get; set; }
        public decimal actualQuantity { get; set; }
        public decimal actualRate { get; set; }
    }
    public class SchedulePeriodForCreate
    {
        public bool applyFromBase { get; set; }
        public int cpi { get; set; }
        public string name { get; set; }
        public bool roundTo2Decimal { get; set; }
    }
}
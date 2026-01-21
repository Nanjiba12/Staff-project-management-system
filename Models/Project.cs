using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EvidenceMaster.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public decimal PaymentAmount { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EvidenceMaster.Models
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsPermanent { get; set; }
        public string ImageUrl { get; set; }
        public virtual ICollection<ProjectDetail> ProjectDetails { get; set; }
    }
}
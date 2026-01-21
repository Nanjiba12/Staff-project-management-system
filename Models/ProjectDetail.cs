using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EvidenceMaster.Models
{
    public class ProjectDetail
    {
        public int ProjectDetailId { get; set; }
        public int StaffId { get; set; }
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; }
    }
}
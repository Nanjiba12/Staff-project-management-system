using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EvidenceMaster.Models
{
    public class StaffRequest
    {
        public Staff Staff { get; set; }
        public byte[] ImageFile { get; set; }
        public string ImageFileName { get; set; }
    }
}
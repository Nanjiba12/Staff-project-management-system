using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace EvidenceMaster.Models
{
    public class StafDbContext : DbContext
    {
        public StafDbContext() : base("StafDbContext") { }
        public DbSet<Staff> StaffMembers { get; set; }
        public DbSet<ProjectDetail> ProjectDetails { get; set; }
        public DbSet<Project> Projects { get; set; }
    }
    
}
namespace EvidenceMaster.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initialcreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectDetails",
                c => new
                    {
                        ProjectDetailId = c.Int(nullable: false, identity: true),
                        StaffId = c.Int(nullable: false),
                        ProjectId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ProjectDetailId)
                .ForeignKey("dbo.Projects", t => t.ProjectId, cascadeDelete: true)
                .ForeignKey("dbo.Staffs", t => t.StaffId, cascadeDelete: true)
                .Index(t => t.StaffId)
                .Index(t => t.ProjectId);
            
            CreateTable(
                "dbo.Projects",
                c => new
                    {
                        ProjectId = c.Int(nullable: false, identity: true),
                        ProjectName = c.String(),
                        PaymentAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.ProjectId);
            
            CreateTable(
                "dbo.Staffs",
                c => new
                    {
                        StaffId = c.Int(nullable: false, identity: true),
                        StaffCode = c.String(),
                        StaffName = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        IsPermanent = c.Boolean(nullable: false),
                        ImageUrl = c.String(),
                    })
                .PrimaryKey(t => t.StaffId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectDetails", "StaffId", "dbo.Staffs");
            DropForeignKey("dbo.ProjectDetails", "ProjectId", "dbo.Projects");
            DropIndex("dbo.ProjectDetails", new[] { "ProjectId" });
            DropIndex("dbo.ProjectDetails", new[] { "StaffId" });
            DropTable("dbo.Staffs");
            DropTable("dbo.Projects");
            DropTable("dbo.ProjectDetails");
        }
    }
}

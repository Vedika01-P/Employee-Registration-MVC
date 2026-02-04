namespace DemoTasks.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Createpasswords",
                c => new
                    {
                        EmpId = c.Int(nullable: false, identity: true),
                        Password = c.String(maxLength: 100),
                        ConfirmPassword = c.String(),
                    })
                .PrimaryKey(t => t.EmpId);
            
            CreateTable(
                "dbo.EmpRegistrations",
                c => new
                    {
                        EmpId = c.Int(nullable: false, identity: true),
                        Fullname = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false, maxLength: 100),
                        MobileNo = c.String(maxLength: 15),
                        Gender = c.String(maxLength: 10),
                        EmpAddress = c.String(maxLength: 200),
                        PasswordHash = c.String(),
                        IsPasswordSet = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.EmpId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.EmpRegistrations");
            DropTable("dbo.Createpasswords");
        }
    }
}

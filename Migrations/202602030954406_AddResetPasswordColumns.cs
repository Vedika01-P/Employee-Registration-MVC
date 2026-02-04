namespace DemoTasks.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddResetPasswordColumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EmpRegistrations", "ResetToken", c => c.String());
            AddColumn("dbo.EmpRegistrations", "ResetTokenExpiry", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.EmpRegistrations", "ResetTokenExpiry");
            DropColumn("dbo.EmpRegistrations", "ResetToken");
        }
    }
}

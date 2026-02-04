namespace DemoTasks.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangePasswordColumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EmpRegistrations", "Password", c => c.String());
            DropColumn("dbo.EmpRegistrations", "PasswordHash");
        }
        
        public override void Down()
        {
            AddColumn("dbo.EmpRegistrations", "PasswordHash", c => c.String());
            DropColumn("dbo.EmpRegistrations", "Password");
        }
    }
}

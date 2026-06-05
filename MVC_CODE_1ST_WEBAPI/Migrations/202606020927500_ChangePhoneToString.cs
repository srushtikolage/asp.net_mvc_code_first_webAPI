namespace MVC_CODE_1ST_WEBAPI.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangePhoneToString : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Banks", "cphone", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Banks", "cphone", c => c.Int(nullable: false));
        }
    }
}

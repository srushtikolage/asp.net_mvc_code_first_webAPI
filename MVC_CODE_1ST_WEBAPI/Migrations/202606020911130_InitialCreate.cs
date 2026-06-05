namespace MVC_CODE_1ST_WEBAPI.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Banks",
                c => new
                    {
                        cid = c.Int(nullable: false, identity: true),
                        cname = c.String(),
                        caccno = c.String(),
                        branch = c.String(),
                        cphone = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.cid);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Banks");
        }
    }
}

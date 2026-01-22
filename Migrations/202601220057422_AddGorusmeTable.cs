namespace Satistemsilcisi4.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGorusmeTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Gorusmes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SirketId = c.Int(nullable: false),
                        GorusmeTarihi = c.DateTime(nullable: false),
                        GorusmeNotu = c.String(),
                        GorusmeTuru = c.String(),
                        SonrakiAksiyonTarihi = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sirkets", t => t.SirketId, cascadeDelete: true)
                .Index(t => t.SirketId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Gorusmes", "SirketId", "dbo.Sirkets");
            DropIndex("dbo.Gorusmes", new[] { "SirketId" });
            DropTable("dbo.Gorusmes");
        }
    }
}

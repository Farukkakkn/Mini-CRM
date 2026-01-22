namespace Satistemsilcisi4.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IlkOlusturma : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Sirkets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ad = c.String(),
                        YetkiliKisi = c.String(),
                        Telefon = c.String(),
                        Email = c.String(),
                        OlusturulmaTarihi = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Sirkets");
        }
    }
}

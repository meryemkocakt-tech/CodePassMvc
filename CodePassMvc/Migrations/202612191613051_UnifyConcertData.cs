namespace CodePassMvc.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UnifyConcertData : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.CartItems", newName: "OrderItems");
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Username = c.String(nullable: false, maxLength: 100),
                        ArtistId = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CardLast4 = c.String(maxLength: 4),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Artists", t => t.ArtistId)
                .Index(t => t.Code, unique: true)
                .Index(t => t.ArtistId);
            
            AddColumn("dbo.Artists", "EventDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Seats", "RowVersion", c => c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"));
            AddColumn("dbo.OrderItems", "OrderId", c => c.Int(nullable: false));
            AlterColumn("dbo.Artists", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Artists", "Image", c => c.String(maxLength: 500));
            AlterColumn("dbo.Artists", "City", c => c.String(maxLength: 100));
            AlterColumn("dbo.Artists", "Venue", c => c.String(maxLength: 150));
            AlterColumn("dbo.Seats", "Block", c => c.String(maxLength: 5));
            AlterColumn("dbo.OrderItems", "Block", c => c.String(maxLength: 5));
            CreateIndex("dbo.OrderItems", "OrderId");
            AddForeignKey("dbo.OrderItems", "OrderId", "dbo.Orders", "Id", cascadeDelete: true);
            DropColumn("dbo.Artists", "Date");
            DropColumn("dbo.Artists", "VenueId");
            DropTable("dbo.Concerts");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Concerts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ArtistName = c.String(),
                        ConcertName = c.String(),
                        Date = c.DateTime(nullable: false),
                        Location = c.String(),
                        ImageUrl = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Artists", "VenueId", c => c.Int(nullable: false));
            AddColumn("dbo.Artists", "Date", c => c.String());
            DropForeignKey("dbo.OrderItems", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Orders", "ArtistId", "dbo.Artists");
            DropIndex("dbo.Orders", new[] { "ArtistId" });
            DropIndex("dbo.Orders", new[] { "Code" });
            DropIndex("dbo.OrderItems", new[] { "OrderId" });
            AlterColumn("dbo.OrderItems", "Block", c => c.String());
            AlterColumn("dbo.Seats", "Block", c => c.String());
            AlterColumn("dbo.Artists", "Venue", c => c.String());
            AlterColumn("dbo.Artists", "City", c => c.String());
            AlterColumn("dbo.Artists", "Image", c => c.String());
            AlterColumn("dbo.Artists", "Name", c => c.String());
            DropColumn("dbo.OrderItems", "OrderId");
            DropColumn("dbo.Seats", "RowVersion");
            DropColumn("dbo.Artists", "EventDate");
            DropTable("dbo.Orders");
            RenameTable(name: "dbo.OrderItems", newName: "CartItems");
        }
    }
}

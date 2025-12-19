namespace CodePassMvc.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AdminPanelSon : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Concerts", "Date", c => c.DateTime(nullable: false));
            AddColumn("dbo.Concerts", "Location", c => c.String());
            AddColumn("dbo.Concerts", "ImageUrl", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Concerts", "ImageUrl");
            DropColumn("dbo.Concerts", "Location");
            DropColumn("dbo.Concerts", "Date");
        }
    }
}

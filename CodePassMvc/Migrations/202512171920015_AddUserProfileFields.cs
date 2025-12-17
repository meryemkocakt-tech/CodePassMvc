namespace CodePassMvc.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserProfileFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Artists", "Venue", c => c.String());
            AddColumn("dbo.Users", "BirthDate", c => c.DateTime());
            AddColumn("dbo.Users", "NationalId", c => c.String(maxLength: 11));
            AddColumn("dbo.Users", "PhoneNumber", c => c.String(maxLength: 20));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "PhoneNumber");
            DropColumn("dbo.Users", "NationalId");
            DropColumn("dbo.Users", "BirthDate");
            DropColumn("dbo.Artists", "Venue");
        }
    }
}

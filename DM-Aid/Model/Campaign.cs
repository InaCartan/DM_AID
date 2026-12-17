using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DM_Aid.Model
{
    [Table("campaign")]
    public class Campaign : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }


        [Column("campaign_name")]
        public string CampaignName { get; set; } = string.Empty;

        [Column("description")]
        public string Description { get; set; } = string.Empty;



        [Column("image_url")]
        public string ImageUrl { get; set; } = string.Empty;

        [Column("image_path")]
        public string ImagePath { get; set; } = string.Empty;

        
        [Column("region")]
        public string Region { get; set; } = string.Empty;



        [Column("made_at", ignoreOnInsert: true)]
        public DateTime MadeAt { get; set; }

    }
}

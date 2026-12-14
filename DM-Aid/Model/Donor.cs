using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DM_Aid.Model
{
    [Table("donor")]
    public class Donor : BaseModel
    {
        [PrimaryKey("id", false)]
        public string Id { get; set; } = string.Empty;

        [Column("donor_name")]
        public string donorName { get; set; } = string.Empty;


        [Column("profile_image_url")]
        public string ProfileImageUrl { get; set; } = string.Empty;

        [Column("profile_image_path")]
        public string ProfileImagePath { get; set; } = string.Empty;


        [Column("made_at", ignoreOnInsert: true)]
        public DateTime MadeAt { get; set; }


    }
}

using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DM_Aid.Model
{
    [Table("donation")]
    public class Donation : BaseModel
    {

        [PrimaryKey("id", false)]
        public long Id { get; set; }


        [Column("amount")]
        public int Amount { get; set; }

        [Column("message")]
        public string Message { get; set; } = string.Empty;



        [Column("donor_id")]
        public long DonorId { get; set; }

        [Reference(typeof(Donor), includeInQuery: true)] // Foreign key to Donor
        public Donor? Donor { get; set; }


        [Column("campaign_id")]
        public long CampaignId { get; set; }

        [Reference(typeof(Campaign), includeInQuery: true)] // Foreign key to Campaign
        public Campaign? Campaign { get; set; }



    }
}

using DM_Aid.Services.Interfaces;
using DM_Aid.Model;
using Supabase;

namespace DM_Aid.Services
{
    public class DataService : IDataService
    {
        private readonly Client _supabaseClient;


        public DataService(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }


        public async Task<Donor?> GetDonor(string id)
        {
            return await _supabaseClient.From<Donor>()
                .Where(donor => donor.Id == id)
                .Single();
        }

        public async Task<IEnumerable<Campaign>> GetCampaign()
        {
            // In Shaa Allah ta'ala, get all campaigns from Campaigns table 
            var response = await _supabaseClient.From<Campaign>().Get();

            return response.Models.OrderByDescending(c => c.MadeAt);
        }

    }
}

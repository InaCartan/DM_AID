using DM_Aid.Model;

namespace DM_Aid.Services.Interfaces
{
    public interface IDataService
    {
        // -- Admin --
        Task<Donor?> GetDonor(string id);

        // -- Campaign -- 
        Task<IEnumerable<Campaign>> GetCampaign();
    }
}

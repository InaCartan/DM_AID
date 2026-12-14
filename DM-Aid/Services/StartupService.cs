using DM_Aid.Services.Interfaces;
using Supabase;

namespace DM_Aid.Services
{
    public class StartupService : IStartupService
    {
        private readonly Client _client;

        public StartupService(Client client)
        {
            _client = client;
        }

        public async Task InitializeAsync()
        {
            await _client.InitializeAsync();
        }
    }
}

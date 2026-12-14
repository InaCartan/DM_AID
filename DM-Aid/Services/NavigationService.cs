using DM_Aid.Services.Interfaces;
using Supabase;

namespace DM_Aid.Services
{
    public class NavigationService : INavigationService
    {
        public async Task GoToAsyncWithObject(string route, IDictionary<string, object> parameters)
        {
            if (Shell.Current == null)
                return;

            await Shell.Current.GoToAsync(route, parameters);
        }

        public async Task GoToAsync(string route)
        {
            if (Shell.Current == null)
                return;

            await Shell.Current.GoToAsync(route);
        }

        public async Task GoBackAsync()
        {
            if (Shell.Current == null)
                return;

            await Shell.Current.GoToAsync("..");
        }
    }
}
